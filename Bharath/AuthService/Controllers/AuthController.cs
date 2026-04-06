using AuthService.DTOs;
using AuthService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            return Ok(new { message = _service.Register(dto) });
        }

        
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = _service.Login(dto);

            if (token == null)
                return Unauthorized(new { message = "Invalid credentials ❌" });

            return Ok(new { token });
        }

        // 🔒 PROTECTED
        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok("Authorized ✅");
        }

        // 🔒 ADMIN ONLY
        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult AdminOnly()
        {
            return Ok("Admin access granted ");
        }
        [AllowAnonymous]
        [HttpGet("generate-hash")]
        public IActionResult GenerateHash()
        {
            var hash = BCrypt.Net.BCrypt.HashPassword("admin123");
            return Ok(hash);
        }
    }
}