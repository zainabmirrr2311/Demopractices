namespace DemoPractice.DTOs.CourseDtos
{
    public class CourseResponseDto
    {
        public string CourseId { get; set; } = null!;

        public string CourseName { get; set; } = null!;

        public string CourseDescription { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}