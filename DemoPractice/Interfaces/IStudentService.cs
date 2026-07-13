public interface IStudentService
{
    Task<StudentResponseDto> CreateStudentAsync(CreateStudentDto dto);// task means asynchronous function

    Task<StudentResponseDto> GetStudentByIdAsync(string studentId);

    Task<IEnumerable<StudentResponseDto>> GetAllStudentsAsync();

    Task<StudentResponseDto> UpdateStudentAsync(
        string studentId,
        UpdateStudentDto dto);

    Task DeleteStudentAsync(string studentId);  //" ASYNC This method can do some work in the background without making the program wait."
}