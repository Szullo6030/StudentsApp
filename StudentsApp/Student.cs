namespace StudentsApp
{
    public class Student
    {
        public int Id { get; set; }         // CSV-ben van, DB-ben AUTO_INCREMENT
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
    }
}
