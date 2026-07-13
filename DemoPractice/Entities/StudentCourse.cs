namespace DemoPractice.Entities
{
    public class StudentCourse
    {
        public string StudentCourseId {  get; set; }    =Guid.NewGuid().ToString(); 
        public string StudentId { get; set; } = null!;
        public Student Student { get; set; }=null!; 
        public string CourseId { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
