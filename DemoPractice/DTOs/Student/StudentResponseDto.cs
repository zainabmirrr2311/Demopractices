public class StudentResponseDto
{
    public string StudentId { get; set; } = null!;
    public string StudentName { get; set; } = null!;
    public string StudentEmail { get; set; } = null!;
    public int StudentAge { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}