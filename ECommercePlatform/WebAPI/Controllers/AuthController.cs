using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPI.Models;
using WebAPI.DTOs;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // AuthController: Handles user authentication, registration, and password changes.
    public class AuthController : ControllerBase
    {
        private readonly EcommerceDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(EcommerceDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        // Register: Registers a new user. Checks if the username already exists, hashes the password, and saves the user to the database.
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                return BadRequest("Username already exists.");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Email = dto.Email,
                Role = "User"
            };
            _context.Users.Add(user);
            _context.SaveChanges();

            // Add log entry for successful registration
            _context.Logs.Add(new Log
            {
                Level = "Info",
                Message = $"User {user.Username} registered.",
                Timestamp = DateTime.Now
            });
            _context.SaveChanges();

            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        // Login: Authenticates a user. Verifies the username and password, generates a JWT token, and returns it.
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                // Add log entry for failed login
                _context.Logs.Add(new Log
                {
                    Level = "Warning",
                    Message = $"Failed login attempt for username: {dto.Username}",
                    Timestamp = DateTime.Now
                });
                _context.SaveChanges();
                return Unauthorized("Invalid username or password.");
            }

            // Add log entry for successful login
            _context.Logs.Add(new Log
            {
                Level = "Info",
                Message = $"User {user.Username} logged in.",
                Timestamp = DateTime.Now
            });
            _context.SaveChanges();

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return Ok(new { token = tokenHandler.WriteToken(token) });
        }

        [HttpPost("changepassword")]
        // ChangePassword: Changes the user's password. Verifies the current password, hashes the new password, and updates the database.
        public IActionResult ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            _context.SaveChanges();
            return Ok("Password changed successfully.");
        }
    }
}
