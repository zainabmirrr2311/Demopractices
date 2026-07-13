using System.ComponentModel.DataAnnotations;

namespace DemoPractice.DTOs.CourseDtos
{
    public class UpdateCourseDto
    {
        [Required]
        [MaxLength(100)]
        public string CourseName { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string CourseDescription { get; set; } = null!;
    }
}