using System;
using System.Collections.Generic;
using System.IO;

namespace StudentsApp
{
    public static class CsvLoader
    {
        // Elvárt formátum:
        // Id,Name,Email,Age
        // 1,Alice,alice@example.com,20
        public static List<Student> LoadStudents(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("A CSV fájl nem található.", path);

            var lines = File.ReadAllLines(path);
            var list = new List<Student>();

            if (lines.Length <= 1) return list; // csak fejléc vagy üres

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length != 4) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[3], out int age)) continue;

                list.Add(new Student
                {
                    Id = id,
                    Name = parts[1].Trim(),
                    Email = parts[2].Trim(),
                    Age = age
                });
            }

            return list;
        }
    }
}
