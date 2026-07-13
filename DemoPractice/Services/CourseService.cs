using DemoPractice.DataContext;
using DemoPractice.DTOs.CourseDtos;
using DemoPractice.Entities;
using DemoPractice.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DemoPractice.Services
{
    public class CourseService : ICourseService
    {
        private readonly DemoPracticeDbContext _context;

        public CourseService(DemoPracticeDbContext context)
        {
            _context = context;
        }

        public async Task<CourseResponseDto> CreateCourseAsync(
            CreateCourseDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            bool courseExists = await _context.Courses
                .AnyAsync(c =>
                    c.CourseName.ToLower() ==
                    dto.CourseName.ToLower());

            if (courseExists)
                throw new InvalidOperationException(
                    "Course already exists.");

            var course = new Course
            {
                CourseName = dto.CourseName.Trim(),
                CourseDescription = dto.CourseDescription.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Courses.AddAsync(course);

            await _context.SaveChangesAsync();

            return MapToDto(course);
        }

        public async Task<IEnumerable<CourseResponseDto>>
            GetAllCoursesAsync()
        {
            var courses = await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.CourseName)
                .ToListAsync();

            return courses.Select(MapToDto);
        }

        public async Task<CourseResponseDto>
            GetCourseByIdAsync(string courseId)
        {
            if (string.IsNullOrWhiteSpace(courseId))
                throw new ArgumentException(
                    "Course Id cannot be empty.");

            var course = await _context.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.CourseId == courseId);

            if (course == null)
                throw new KeyNotFoundException(
                    $"Course with Id {courseId} not found.");

            return MapToDto(course);
        }

        public async Task<CourseResponseDto>
            UpdateCourseAsync(
                string courseId,
                UpdateCourseDto dto)
        {
            if (string.IsNullOrWhiteSpace(courseId))
                throw new ArgumentException(
                    "Course Id cannot be empty.");

            var course = await _context.Courses
                .FirstOrDefaultAsync(c =>
                    c.CourseId == courseId);

            if (course == null)
                throw new KeyNotFoundException(
                    $"Course with Id {courseId} not found.");

            bool duplicateCourse = await _context.Courses
                .AnyAsync(c =>
                    c.CourseId != courseId &&
                    c.CourseName.ToLower() ==
                    dto.CourseName.ToLower());

            if (duplicateCourse)
                throw new InvalidOperationException(
                    "Another course already exists with this name.");

            course.CourseName = dto.CourseName.Trim();
            course.CourseDescription = dto.CourseDescription.Trim();
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(course);
        }

        public async Task<bool> DeleteCourseAsync(
            string courseId)
        {
            if (string.IsNullOrWhiteSpace(courseId))
                throw new ArgumentException(
                    "Course Id cannot be empty.");

            var course = await _context.Courses
                .FirstOrDefaultAsync(c =>
                    c.CourseId == courseId);

            if (course == null)
                throw new KeyNotFoundException(
                    $"Course with Id {courseId} not found.");

            _context.Courses.Remove(course);

            await _context.SaveChangesAsync();

            return true;
        }

        private static CourseResponseDto MapToDto(
            Course course)
        {
            return new CourseResponseDto
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                CourseDescription = course.CourseDescription,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
        }
    }
}