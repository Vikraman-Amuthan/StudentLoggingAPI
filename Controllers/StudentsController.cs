
using Microsoft.AspNetCore.Mvc;
using StudentLoggingAPI.Models;

namespace StudentLoggingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Vikram", Department = "ECE", Age = 21 },
            new Student { Id = 2, Name = "Arun", Department = "CSE", Age = 22 },
            new Student { Id = 3, Name = "Priya", Department = "IT", Age = 21 }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                if (id == -1)
                {
                    throw new InvalidOperationException(
                        "Simulated unexpected error"
                    );
                }

                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id
                    );

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully",
                    id
                );

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student ID {StudentId}",
                    id
                );

                return StatusCode(500, "Internal Server Error");
            }
        }
    }
}
