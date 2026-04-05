using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Repositories.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StudentRepository> _logger;

        public StudentRepository(AppDbContext context, ILogger<StudentRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all students");
            return await _context.Students.OrderBy(s => s.Name).ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Fetching student ID: {Id}", id);
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> CreateAsync(Student student)
        {
            _logger.LogInformation("Creating student: {Name}", student.Name);
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> UpdateAsync(int id, Student student)
        {
            var existing = await _context.Students.FindAsync(id);
            if (existing is null)
            {
                _logger.LogWarning("Student ID {Id} not found for update", id);
                return null;
            }

            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Age = student.Age;
            existing.Course = student.Course;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Updated student ID: {Id}", id);
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student is null)
            {
                _logger.LogWarning("Student ID {Id} not found for deletion", id);
                return false;
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted student ID: {Id}", id);
            return true;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Students
                                 .AnyAsync(s => s.Email.ToLower() == email.ToLower());
        }
    }
}