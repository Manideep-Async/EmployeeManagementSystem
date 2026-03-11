using EmployeeManagement.API.Helpers;
using EmployeeManagement.Core.DTOs;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Responses;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtHelper _jwt;

        public AuthController(AppDbContext context, JwtHelper jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == request.Email);

            if (user == null)
                return Unauthorized(ApiResponse<string>.Fail("Invalid email"));

            bool validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!validPassword)
                return Unauthorized(ApiResponse<string>.Fail("Invalid password"));

            var token = _jwt.GenerateToken(user.Email);

            return Ok(ApiResponse<object>.SuccessResponse(new
            {
                token
            }, "Login successful"));
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(LoginRequest request)
        {
            var exists = _context.Users
                .Any(x => x.Email == request.Email);

            if (exists)
                return BadRequest(ApiResponse<string>.Fail("User already exists"));

            var user = new User
            {
                Email = request.Email,
                Username = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                RoleId = 1,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.SuccessResponse(null, "User registered"));
        }
    }
}
