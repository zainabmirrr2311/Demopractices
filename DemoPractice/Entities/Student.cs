namespace DemoPractice.Entities
{
    public class Student
    {
        public string StudentId { get; set; } = Guid.NewGuid().ToString();
        public string StudentName { get; set; } = null!;
        public string StudentEmail { get; set;} = null!;    
        public int StudentAge { get; set;}
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<StudentCourse> StudentCourses { get; set; }  =new List<StudentCourse>(); 

    }
}
