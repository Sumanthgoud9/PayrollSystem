using Microsoft.AspNetCore.Mvc;
using PayrollSystem.Models;
using PayrollSystem.Services;

namespace PayrollSystem.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthApiController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _authService.Login(model);

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(result);
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool success = _authService.Register(model);

            if (!success)
                return BadRequest(new { message = "Registration failed." });

            return Ok(new { message = "Account created successfully." });
        }
    }
}