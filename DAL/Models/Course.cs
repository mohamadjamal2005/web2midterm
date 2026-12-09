namespace DAL.Models
{
    public class Course
    {
        public int courseId { get; set; }

        public string courseName { get; set; }

        public string courseCode { get; set; }

        public int credits { get; set; }

        public ICollection<Registration> registrations { get; set; }
    }
}