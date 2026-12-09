namespace DAL.Models
{
    public class Student
    {
        public int studentId { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public string email { get; set; }

        public ICollection<Registration> registrations { get; set; }
    }
}