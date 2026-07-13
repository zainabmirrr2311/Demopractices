using DemoPractice.DTOs.CourseDtos;
using DemoPractice.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DemoPractice.Controllers
{
    [ApiController]
    [Route("api/course")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(
            ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse(
            [FromBody] CreateCourseDto dto)
        {
            var result =
                await _courseService.CreateCourseAsync(dto);

            return CreatedAtAction(
                nameof(GetCourseById),
                new { id = result.CourseId },
                result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var result =
                await _courseService.GetAllCoursesAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(
            string id)
        {
            var result =
                await _courseService.GetCourseByIdAsync(id);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(
            string id,
            UpdateCourseDto dto)
        {
            var result =
                await _courseService
                .UpdateCourseAsync(id, dto);

            return Ok(result);
        }

        [HttpDelete("{id}")]  
        public async Task<IActionResult> DeleteCourse(
            string id)
        {
            await _courseService
                .DeleteCourseAsync(id);

            return NoContent();
        }
    }
}