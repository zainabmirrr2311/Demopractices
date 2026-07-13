using DemoPractice.DTOs.CourseDtos;

namespace DemoPractice.Interfaces
{
    public interface ICourseService
    {
        Task<CourseResponseDto> CreateCourseAsync(CreateCourseDto dto);

        Task<CourseResponseDto> GetCourseByIdAsync(string courseId);

        Task<IEnumerable<CourseResponseDto>> GetAllCoursesAsync();

        Task<CourseResponseDto> UpdateCourseAsync(
            string courseId,
            UpdateCourseDto dto);

        Task<bool> DeleteCourseAsync(string courseId);
    }
}