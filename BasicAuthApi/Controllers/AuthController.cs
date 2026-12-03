using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace BasicAuthApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(JwtTokenService tokenService) : ControllerBase
    {
        public record LoginRequest(string username, string password);
        private static readonly List<RefreshToken> refreshTokens = [];

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.username != "admin" && request.password != "admin")
            {
                return Unauthorized(StatusCode(1));
            }
            var userId = "101";
            var token = tokenService.GenerateToken(userId, request.username, request.password);
            var refreshToken = tokenService.GenerateRefreshToken(userId);
            refreshTokens.Add(refreshToken);
            return Ok(new { Token = token });
        }

        [HttpPost("Refresh")]
        public IActionResult Refresh([FromBody] RefreshRequest request)
        {
            var storedToken = refreshTokens.FirstOrDefault(t => t.Token == request.RefreshToken);
            if (storedToken == null || storedToken.IsRevoked || storedToken.Expires < DateTime.UtcNow)
            {
                return BadRequest("Invalid or expired refresh token");
            }
            storedToken.IsRevoked = true;
            var newAccessToken = tokenService.GenerateToken(storedToken.UserId, "admin", "admin");
            var newRefreshToken = tokenService.GenerateRefreshToken(storedToken.UserId);
            refreshTokens.Add(newRefreshToken);
            return Ok(new AuthResponse(newAccessToken, newRefreshToken.Token));
        }

        [Authorize]
        [HttpGet("secure")]
        public IActionResult GetSecureData()
        {
            return Ok(new { Message = "Secure data", User = User.Identity?.Name });
        }
    }
}
