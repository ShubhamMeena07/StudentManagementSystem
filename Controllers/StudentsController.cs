using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Services.Interfaces;
using StudentManagementSystem.Services.Interfaces.StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]       // Route becomes: /api/students
    [Authorize]                        // ALL endpoints require a valid JWT token
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        // GET /api/students — Get all students
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<StudentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("GET /api/students called");
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(students); // 200 OK
        }

        // GET /api/students/5 — Get a specific student
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
                return NotFound(new { message = $"Student with ID {id} was not found." }); // 404

            return Ok(student); // 200 OK
        }

        // POST /api/students — Create a new student
        [HttpPost]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // 400

            var created = await _studentService.CreateStudentAsync(dto);

            // 201 Created + Location header pointing to the new resource
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/students/5 — Update a student
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _studentService.UpdateStudentAsync(id, dto);

            if (updated == null)
                return NotFound(new { message = $"Student with ID {id} was not found." });

            return Ok(updated); // 200 OK
        }

        // DELETE /api/students/5 — Delete a student
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id);

            if (!result)
                return NotFound(new { message = $"Student with ID {id} was not found." });

            return NoContent(); // 204 — success but nothing to return
        }
    }
}