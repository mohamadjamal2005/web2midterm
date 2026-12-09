using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class CreateRegistrationDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int studentId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int courseId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int semesterId { get; set; }
    }
}