using DemoPractice.Entities; //to access all the entities
using Microsoft.EntityFrameworkCore; // import all core classes DbContext DbSet ModelBuilde DeleteBehavior
// alll the relationships and structure will be defined here 

namespace DemoPractice.DataContext
{
    public class DemoPracticeDbContext: DbContext //inherit
    {
        public DemoPracticeDbContext(DbContextOptions<DemoPracticeDbContext> options) : base(options) { }   

        public DbSet<Course> Courses { get; set; }  
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentCourse> StudentsCourses { get;  set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>() //here i took studentcourse for defining relationship as its child
                .HasOne(s => s.Student) //studentCourse has one student
                .WithMany(sc => sc.StudentCourses) //student has many studentcourse record
                .HasForeignKey(s => s.StudentId) //studentcourse has student foriegn key
                .OnDelete(DeleteBehavior.Cascade);// every corresponding record to an id should be deleted



            modelBuilder.Entity<StudentCourse>()
                .HasOne(c => c.Course)
                .WithMany(sc => sc.StudentCourses)
                .HasForeignKey(c =>c.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }


    }
}                                               
