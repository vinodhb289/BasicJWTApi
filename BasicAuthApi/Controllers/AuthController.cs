using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace BasicAuthApi.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(JwtTokenService tokenService):ControllerBase
    {
        public record LoginRequest(string username, string password);

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.username != "admin" && request.password != "admin")
            {
                return Unauthorized(StatusCode(1));
            }

            var token = tokenService.GenerateToken(request.username, request.password);
            return Ok(new { Token = token });
        }

        [Authorize]
        [HttpGet("secure")]
        public IActionResult GetSecureData()
        {
            return Ok("secure data");
        }
    }
}
