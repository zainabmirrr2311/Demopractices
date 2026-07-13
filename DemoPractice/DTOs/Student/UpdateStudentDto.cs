using System.ComponentModel.DataAnnotations;

public class UpdateStudentDto
{
    [Required]
    [MaxLength(100)]
    public string StudentName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string StudentEmail { get; set; } = null!;

    [Range(1, 100)]
    public int StudentAge { get; set; }
}