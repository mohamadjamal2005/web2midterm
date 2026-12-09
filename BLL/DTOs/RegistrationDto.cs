namespace BLL.DTOs
{
    public class RegistrationDto
    {
        public int registrationId { get; set; }

        public int studentId { get; set; }
        public string studentName { get; set; }

        public int courseId { get; set; }
        public string courseName { get; set; }

        public int semesterId { get; set; }
        public string semesterName { get; set; }
    }
}