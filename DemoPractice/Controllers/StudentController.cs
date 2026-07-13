using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

[ApiController]
[Route("api/student")]

public class StudentController:ControllerBase{ 
    private readonly StudentService _studentService;    
     
public StudentController(StudentService studentService)
    {
        _studentService = studentService;
    }
    
    [HttpPost]
    
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto dto)
    {
        var result= await _studentService.CreateStudentAsync(dto);

        return CreatedAtAction(
            nameof(GetStudentById),
            new { id = result.StudentId },
            result);

    }

    [HttpGet]
    public async Task<IActionResult> GetAllStudents()
    {
        var result =
            await _studentService.GetAllStudentsAsync();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetStudentById(
        string id)
    {
        var result =
            await _studentService.GetStudentByIdAsync(id);

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(
        string id,
        [FromBody] UpdateStudentDto dto)
    {
        var result =
            await _studentService.UpdateStudentAsync(id, dto);

        return Ok(result);
    }

    [HttpDelete("{id}")]
   public async Task<IActionResult> DeleteStudent(
        string id)
    {
        await _studentService.DeleteStudentAsync(id);

        return NoContent();
    }
} 