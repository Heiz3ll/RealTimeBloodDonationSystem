using BloodDonationSystem.Application.Interfaces;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

/*namespace BloodDonationSystem.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IIdentityService _identityService;

        public AuthController(IdentityService identityService)
        {
            _identityService = identityService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var userId = await _identityService.RegisterAsync(
                request.Email,
                request.Password,
                request.Role);

            return Ok(new { userId });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var token = await _identityService.LoginAsync(
                request.Email,
                request.Password);

            return Ok(new { accessToken = token });
        }
    }
}*/