using BPS_API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace BPS_API.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Models.LoginModel request)
        {
            var data = await _authService.LoginAsync(request.emp_id, request.password, request.uniqueid);

            if (data == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(new
            {
                empid = data.emp_id,
                name = data.name,
                message = "Login successful",
                success = true
            });
        }
    }
}
