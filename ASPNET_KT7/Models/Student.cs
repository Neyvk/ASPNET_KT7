namespace ASPNET_KT7.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Group { get; set; } = string.Empty;
    }
}