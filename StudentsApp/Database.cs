using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace StudentsApp
{
    public class Database
    {
        private readonly string _connStr;

        public object ConfigurationManager { get; }

        public Database()
        {
            _connStr = ConfigurationManager.AppSettings["MySqlConnectionString"];
            if (string.IsNullOrWhiteSpace(_connStr))
                throw new InvalidOperationException("Hiányzik a MySqlConnectionString az App.config-ból.");
        }

        public void EnsureTable()
        {
            using var conn = new MySqlConnection(_connStr);
            conn.Open();

            // Biztonságos: ha létezik, nem dob hibát
            const string sql = @"
CREATE TABLE IF NOT EXISTS Students (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100),
    Email VARCHAR(100),
    Age INT
);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        public void InsertStudent(Student s)
        {
            using var conn = new MySqlConnection(_connStr);
            conn.Open();

            const string sql = "INSERT INTO Students (Name, Email, Age) VALUES (@n,@e,@a)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", s.Name);
            cmd.Parameters.AddWithValue("@e", s.Email);
            cmd.Parameters.AddWithValue("@a", s.Age);
            cmd.ExecuteNonQuery();
        }

        public int InsertStudents(IEnumerable<Student> students)
        {
            int saved = 0;
            using var conn = new MySqlConnection(_connStr);
            conn.Open();

            using var tx = conn.BeginTransaction();
            try
            {
                const string sql = "INSERT INTO Students (Name, Email, Age) VALUES (@n,@e,@a)";
                using var cmd = new MySqlCommand(sql, conn, tx);
                cmd.Parameters.Add("@n", MySqlDbType.VarChar);
                cmd.Parameters.Add("@e", MySqlDbType.VarChar);
                cmd.Parameters.Add("@a", MySqlDbType.Int32);

                foreach (var s in students)
                {
                    cmd.Parameters["@n"].Value = s.Name;
                    cmd.Parameters["@e"].Value = s.Email;
                    cmd.Parameters["@a"].Value = s.Age;
                    saved += cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return saved;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<Student> GetStudents()
        {
            var list = new List<Student>();
            using var conn = new MySqlConnection(_connStr);
            conn.Open();

            const string sql = "SELECT Id, Name, Email, Age FROM Students ORDER BY Id";
            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Student
                {
                    Id = r.GetInt32("Id"),
                    Name = r.GetString("Name"),
                    Email = r.GetString("Email"),
                    Age = r.GetInt32("Age")
                });
            }

            return list;
        }
    }
}
