using Microsoft.AspNetCore.Mvc;
using dotnet_web_app.Models;

namespace dotnet_web_app.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        // ============ FAKE DATABASE ============
        // For now, we'll store students in memory (not in real database)
        // Later we'll use SQL Server

        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 20, Gpa = 3.8 },
            new Student { Id = 2, Name = "Bob", Email = "bob@example.com", Age = 21, Gpa = 3.5 },
            new Student { Id = 3, Name = "Charlie", Email = "charlie@example.com", Age = 19, Gpa = 3.9 }
        };

        // ============ ENDPOINT 1: GET ALL STUDENTS ============
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            // Return all students from our fake database
            return Ok(students);
        }

        // ============ ENDPOINT 2: GET STUDENT BY ID ============
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            // Find student with matching ID
            var student = students.FirstOrDefault(s => s.Id == id);

            // If not found, return 404 (Not Found)
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found" });
            }

            // If found, return 200 with student data
            return Ok(student);
        }

        // ============ ENDPOINT 3: CREATE NEW STUDENT ============
        [HttpPost]
        public IActionResult CreateStudent([FromBody] Student student)
        {
            // [FromBody] means the data comes from request body as JSON

            // Validation: Check if name is provided
            if (string.IsNullOrWhiteSpace(student.Name))
            {
                return BadRequest(new { message = "Name is required" });
                // BadRequest = 400 status (something wrong with input)
            }

            // Generate ID (in real app, database does this)
            student.Id = students.Count > 0 ? students.Max(s => s.Id) + 1 : 1;

            // Add to our fake database
            students.Add(student);

            // Return 201 (Created) with the new student
            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        // ============ ENDPOINT 4: UPDATE STUDENT ============
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] Student updatedStudent)
        {
            // Find the student to update
            var student = students.FirstOrDefault(s => s.Id == id);

            // If not found, return 404
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found" });
            }

            // Update the properties
            student.Name = updatedStudent.Name ?? student.Name;  // ?? means "if null, keep old value"
            student.Email = updatedStudent.Email ?? student.Email;
            student.Age = updatedStudent.Age > 0 ? updatedStudent.Age : student.Age;
            student.Gpa = updatedStudent.Gpa > 0 ? updatedStudent.Gpa : student.Gpa;

            // Return 200 with updated student
            return Ok(new { message = "Student updated successfully", student });
        }

        // ============ ENDPOINT 5: DELETE STUDENT ============
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            // Find the student to delete
            var student = students.FirstOrDefault(s => s.Id == id);

            // If not found, return 404
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found" });
            }

            // Remove from fake database
            students.Remove(student);

            // Return 200 with success message
            return Ok(new { message = "Student deleted successfully" });
        }
    }
}