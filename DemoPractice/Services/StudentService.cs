using DemoPractice.DataContext;
using DemoPractice.Entities;
using Microsoft.EntityFrameworkCore;

public class StudentService : IStudentService
{
    private readonly DemoPracticeDbContext _context;

    public StudentService(DemoPracticeDbContext context)  //constructor or dependency injection
    {
        _context = context;
    }

    public async Task<StudentResponseDto> CreateStudentAsync(
        CreateStudentDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        bool emailExists = await _context.Students
            .AnyAsync(x => x.StudentEmail == dto.StudentEmail); //Anyasync chceks if only one is true,here X belongs to table student

        if (emailExists)
            throw new InvalidOperationException(
                "Student with this email already exists.");

        var student = new Student
        {
            StudentName = dto.StudentName,
            StudentEmail = dto.StudentEmail,
            StudentAge = dto.StudentAge,
        };
        //whenevr work with context use await
        await _context.Students.AddAsync(student); //add student to database
        await _context.SaveChangesAsync(); //save data to db

        return MapToDto(student);
    }

    public async Task<IEnumerable<StudentResponseDto>>  //enumerable means collection of items
        GetAllStudentsAsync()
    {
        var students = await _context.Students
            .AsNoTracking() //just fetch data dont track changes
            .ToListAsync(); // it generates select * query and sends it to posgres

        return students.Select(MapToDto);
    }

    public async Task<StudentResponseDto>
        GetStudentByIdAsync(string studentId)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException(
                "Student ID cannot be empty.");

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.StudentId == studentId); //if student exists return  if not the null, finds first student whose id matches

        if (student == null)
            throw new KeyNotFoundException(
                $"Student with ID {studentId} not found.");

        return MapToDto(student);  //convert the response to DTO
    }

    public async Task<StudentResponseDto>
        UpdateStudentAsync(
        string studentId,
        UpdateStudentDto dto)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException(
                "Student ID cannot be empty.");

        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.StudentId == studentId);

        if (student == null)
            throw new KeyNotFoundException(
                $"Student with ID {studentId} not found.");

        bool emailExists = await _context.Students
            .AnyAsync(x =>
                x.StudentEmail == dto.StudentEmail &&  //check if any student using the email already and if the student is not himself using it
                x.StudentId != studentId);

        if (emailExists)
            throw new InvalidOperationException(
                "Email already belongs to another student.");

        student.StudentName = dto.StudentName;
        student.StudentEmail = dto.StudentEmail;
        student.StudentAge = dto.StudentAge;
        student.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(student);
    }

    public async Task DeleteStudentAsync(string studentId)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException(
                "Student ID cannot be empty.");

        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.StudentId == studentId);

        if (student == null)
            throw new KeyNotFoundException(
                $"Student with ID {studentId} not found.");

        _context.Students.Remove(student);

        await _context.SaveChangesAsync();
    }

    private static StudentResponseDto MapToDto(Student student)  //take an entity and convert it into API response model 
    {
        return new StudentResponseDto
        {
            StudentId = student.StudentId,
            StudentName = student.StudentName,
            StudentEmail = student.StudentEmail,
            StudentAge = student.StudentAge,
            CreatedAt = student.CreatedAt,
            UpdatedAt = student.UpdatedAt
        };
    }
}