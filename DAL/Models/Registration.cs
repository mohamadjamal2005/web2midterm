namespace DAL.Models
{
    public class Registration
    {
        public int registrationId { get; set; }

        public DateTime registrationDate { get; set; }

        public int studentId { get; set; }

        public int courseId { get; set; }

        public int semesterId { get; set; }

        public Student student { get; set; }

        public Course course { get; set; }

        public Semester semester { get; set; }
    }
}