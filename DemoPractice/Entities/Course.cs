namespace DemoPractice.Entities
{
    public class Course
    {
        public string CourseId { get; set; } = Guid.NewGuid().ToString();  //to generate a unique random number everytime
        public string CourseName { get; set; } = null!;
        public string CourseDescription { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<StudentCourse> StudentCourses { get; set; }= new List<StudentCourse>(); //list of objects will be passed

    }
}
