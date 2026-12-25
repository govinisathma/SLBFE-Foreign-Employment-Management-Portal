using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SLBFE.Shared.DTOs;
using SLBFE.Shared.Enums;
using SLBFE_API.Data;
using SLBFE_API.Models;
using SLBFE_API.Services;
using Microsoft.EntityFrameworkCore;

namespace SLBFE_API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly JwtService _jwtService;


        public AuthController(AppDbContext context,JwtService jwtService)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
            _jwtService = jwtService;
        }
        /// <summary>
        /// Registers a new user in the system based on the provided role and details.
        /// Performs validation for required fields, duplicate email addresses,
        /// duplicate national IDs, and role-specific requirements before creating
        /// and storing the user with a hashed password.
        /// </summary>
        /// <param name="dto">
        /// The registration data containing user information such as name, email,
        /// password, role, national ID, and affiliation.
        /// </param>
        /// <returns>
        /// Returns:
        /// <list type="bullet">
        /// <item><description>200 OK if the user is registered successfully.</description></item>
        /// <item><description>400 Bad Request if validation fails or duplicate data exists.</description></item>
        /// </list>
        /// </returns>
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            // 🔹 Basic validation
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and Password required");

            // 🔹 Check duplicate email
            if (_context.Users.Any(u => u.Email == dto.Email))
                return BadRequest("Email already exists");
            // 🔹 Check duplicate National ID (only for roles that use it)
            if ((dto.Role == UserRole.JobSeeker || dto.Role == UserRole.InternalOfficer)
                && _context.Users.Any(u => u.NationalId == dto.NationalId))
            {
                return BadRequest("National ID already exists");
            }

            // 🔹 Role-based validation
            if ((dto.Role == UserRole.JobSeeker || dto.Role == UserRole.InternalOfficer)
                && string.IsNullOrWhiteSpace(dto.NationalId))
                return BadRequest("National ID required");

            if (dto.Role == UserRole.ForeignOfficer
                && string.IsNullOrWhiteSpace(dto.Affiliation))
                return BadRequest("Company name required");

            // 🔹 Create user
            var user = new User
            {
                Role = dto.Role,
                NationalId = dto.NationalId,
                Name = dto.Name,
                Email = dto.Email,
                Affiliation = dto.Affiliation
            };

            // 🔐 Hash password (IMPORTANT)
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            // 💾 Save
            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("User registered successfully");
        }
        /// <summary>
        /// Authenticates a user using their email and password.
        /// Verifies the user's credentials, checks whether the account is active,
        /// and generates a JWT token upon successful authentication.
        /// </summary>
        /// <param name="dto">
        /// The login data containing the user's email address and password.
        /// </param>
        /// <returns>
        /// Returns:
        /// <list type="bullet">
        /// <item><description>200 OK with a JWT token if authentication is successful.</description></item>
        /// <item><description>401 Unauthorized if the email or password is invalid.</description></item>
        /// <item><description>401 Unauthorized if the user account has been deactivated.</description></item>
        /// </list>
        /// </returns>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            // 🔹 Find user
            var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            // Prevent deactivated accounts from logging in
            if (!user.IsActive)
                return Unauthorized("Account has been deactivated");

            // 🔹 Verify password
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
          

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid email or password");

            // 🔹 Generate token
            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                message = "Login successful",
                token = token
            });
        }

    }
}