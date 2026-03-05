using Microsoft.AspNetCore.Mvc;
using AuthDemo.Api.Services;

namespace AuthDemo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IdentityService _identityService;

        public AuthController(IdentityService identityService)
        {
            _identityService = identityService;
        }
        [HttpGet("find")]
        public async Task<IActionResult> FindUser([FromQuery] string identifier)
        {
            if (string.IsNullOrEmpty(identifier))
                return BadRequest(new { message = "Identifier is required" });

            // Decodificar el email en caso de venir con caracteres especiales
            string decodedEmail = Uri.UnescapeDataString(identifier);

            var user = await _identityService.GetUserByEmailAsync(decodedEmail);

            if (user != null)
                return Ok(user);

            return NotFound(new { message = "User not found in local database" });
        }
    }
}
