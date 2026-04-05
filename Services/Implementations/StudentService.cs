using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repo, ILogger<StudentService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllStudentsAsync()
        {
            var students = await _repo.GetAllAsync();
            return students.Select(ToDto);
        }

        public async Task<StudentResponseDto?> GetStudentByIdAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("ID must be greater than zero.");
            var student = await _repo.GetByIdAsync(id);
            return student is null ? null : ToDto(student);
        }

        public async Task<StudentResponseDto> CreateStudentAsync(CreateStudentDto dto)
        {
            if (await _repo.EmailExistsAsync(dto.Email))
                throw new InvalidOperationException($"Email '{dto.Email}' is already registered.");

            var student = new Student
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Age = dto.Age,
                Course = dto.Course.Trim(),
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repo.CreateAsync(student);
            _logger.LogInformation("Student created with ID {Id}", created.Id);
            return ToDto(created);
        }

        public async Task<StudentResponseDto?> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            if (id <= 0) throw new ArgumentException("ID must be greater than zero.");

            var student = new Student
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Age = dto.Age,
                Course = dto.Course.Trim()
            };

            var updated = await _repo.UpdateAsync(id, student);
            return updated is null ? null : ToDto(updated);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("ID must be greater than zero.");
            return await _repo.DeleteAsync(id);
        }

        private static StudentResponseDto ToDto(Student s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Age = s.Age,
            Course = s.Course,
            CreatedDate = s.CreatedDate
        };
    }
}