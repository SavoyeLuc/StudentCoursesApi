using Microsoft.AspNetCore.Mvc;
using StudentCoursesApi.Models;

namespace StudentCoursesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // In-memory student data
        private static readonly List<Student> Students = new List<Student>
        {
            new Student { Id = 1, FirstName = "John", LastName = "Doe", Age = 20 },
            new Student { Id = 2, FirstName = "Jane", LastName = "Smith", Age = 22 },
            new Student { Id = 3, FirstName = "Mike", LastName = "Johnson", Age = 19 }
        };

        /// <summary>
        /// Get all students
        /// </summary>
        /// <returns>List of all students</returns>
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetStudents()
        {
            return Ok(Students);
        }

        /// <summary>
        /// Get a specific student by ID
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student object</returns>
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudent(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            
            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }
            
            return Ok(student);
        }
    }
}
