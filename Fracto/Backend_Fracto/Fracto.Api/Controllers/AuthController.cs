using Microsoft.AspNetCore.Mvc;
using Fracto.Data;
using Fracto.Api.DTOs;
using Fracto.Models;
using Fracto.Api.Services;
using BCrypt.Net;

namespace Fracto.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly JwtTokenService _jwt;
        public AuthController(ApplicationDbContext db, JwtTokenService jwt)
        {
            _db = db; _jwt = jwt;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (_db.Users.Any(x => x.Username == dto.Username))
                return BadRequest(new { message = "Username already exists" });

            var user = new User
            {
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role
            };
            _db.Users.Add(user);
            _db.SaveChanges();

            var token = _jwt.CreateToken(user.UserId, user.Username, user.Role);
            return Ok(new AuthResponseDto { Token = token, Username = user.Username, Role = user.Role, UserId = user.UserId });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _db.Users.FirstOrDefault(x => x.Username == dto.Username);
            if (user == null) return Unauthorized("Invalid credentials.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return Unauthorized("Invalid credentials.");

            var token = _jwt.CreateToken(user.UserId, user.Username, user.Role);
            return Ok(new AuthResponseDto { Token = token, Username = user.Username, Role = user.Role, UserId = user.UserId });
        }
    }
}
