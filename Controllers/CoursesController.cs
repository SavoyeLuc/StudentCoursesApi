using Microsoft.AspNetCore.Mvc;
using StudentCoursesApi.Models;

namespace StudentCoursesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        // In-memory course data
        private static readonly List<Course> Courses = new List<Course>
        {
            new Course { Id = 1, CourseName = "Introduction to Computer Science", CourseNumber = "CS101", CourseClassroomLocation = "Room A101" },
            new Course { Id = 2, CourseName = "Data Structures and Algorithms", CourseNumber = "CS201", CourseClassroomLocation = "Room B205" },
            new Course { Id = 3, CourseName = "Software Engineering", CourseNumber = "CS316", CourseClassroomLocation = "Room C301" },
            new Course { Id = 4, CourseName = "Database Systems", CourseNumber = "CS350", CourseClassroomLocation = "Room D150" }
        };

        /// <summary>
        /// Get all courses
        /// </summary>
        /// <returns>List of all courses</returns>
        [HttpGet]
        public ActionResult<IEnumerable<Course>> GetCourses()
        {
            return Ok(Courses);
        }

        /// <summary>
        /// Get a specific course by ID
        /// </summary>
        /// <param name="id">Course ID</param>
        /// <returns>Course object</returns>
        [HttpGet("{id}")]
        public ActionResult<Course> GetCourse(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);
            
            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }
            
            return Ok(course);
        }

        /// <summary>
        /// Get a course by course number (e.g., CS316)
        /// </summary>
        /// <param name="courseNumber">Course number</param>
        /// <returns>Course object</returns>
        [HttpGet("number/{courseNumber}")]
        public ActionResult<Course> GetCourseByNumber(string courseNumber)
        {
            var course = Courses.FirstOrDefault(c => c.CourseNumber.Equals(courseNumber, StringComparison.OrdinalIgnoreCase));
            
            if (course == null)
            {
                return NotFound($"Course with number {courseNumber} not found.");
            }
            
            return Ok(course);
        }
    }
}
