namespace DAL.Models
{
    public class Semester
    {
        public int semesterId { get; set; }

        public string semesterName { get; set; }

        public DateTime startDate { get; set; }

        public DateTime endDate { get; set; }

        public ICollection<Registration> registrations { get; set; }
    }
}