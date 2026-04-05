using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IJwtService jwtService, ILogger<AuthController> logger)
        {
            _jwtService = jwtService;
            _logger = logger;
        }

        // POST /api/auth/login
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Login([FromBody] LoginRequestDto dto)
        {
            // NOTE: In a real app, you'd check against a Users table in the database
            // with hashed passwords. This is simplified for learning purposes.
            if (dto.Username == "admin" && dto.Password == "Admin@123")
            {
                var token = _jwtService.GenerateToken(dto.Username, "Admin");
                var expiryMinutes = 60;

                _logger.LogInformation("User {Username} logged in successfully", dto.Username);

                return Ok(new LoginResponseDto
                {
                    Token = token,
                    Username = dto.Username,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
                });
            }

            _logger.LogWarning("Failed login attempt for username: {Username}", dto.Username);
            return Unauthorized(new { message = "Invalid username or password." });
        }
    }
}