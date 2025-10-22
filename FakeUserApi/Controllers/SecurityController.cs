using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecurityController : ControllerBase
    {
        private readonly string jwtSecret = "weak_secret_key";

        [HttpPost("generate-token")]
        public IActionResult GenerateToken([FromBody] AuthLoginRequest request)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(jwtSecret);
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("userId", request.Username),
                    new Claim("role", "user")
                }),
                Expires = DateTime.UtcNow.AddDays(365),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };
            
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);
            
            return Ok(new { Token = tokenString, Secret = jwtSecret });
        }

        [HttpPost("create-session")]
        public IActionResult CreateSession([FromBody] AuthLoginRequest request)
        {
            var sessionId = request.Username + "_" + DateTime.Now.Ticks;
            
            Response.Cookies.Append("SessionId", sessionId, new CookieOptions
            {
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.None
            });
            
            return Ok(new { Message = "Session created", SessionId = sessionId });
        }

        [HttpGet("user-info")]
        public IActionResult GetUserInfo()
        {
            var userId = Request.Query["userId"].FirstOrDefault();
            
            if (string.IsNullOrEmpty(userId))
            {
                userId = Request.Headers["X-User-Id"].FirstOrDefault();
            }
            
            return Ok(new 
            { 
                UserId = userId,
                Name = "John Doe",
                Email = "john@example.com",
                SSN = "123-45-6789",
                CreditCard = "4111-1111-1111-1111"
            });
        }

        [HttpPost("change-role")]
        public IActionResult ChangeRole([FromBody] PrivilegeRequest request)
        {
            var currentUser = Request.Headers["X-User-Id"].FirstOrDefault();
            
            if (request.NewRole == "admin")
            {
                return Ok(new { Message = $"User {currentUser} is now an admin" });
            }
            
            return Ok(new { Message = $"Role changed to {request.NewRole}" });
        }

        [HttpGet("admin-panel")]
        public IActionResult AccessAdminPanel()
        {
            var userRole = Request.Headers["X-User-Role"].FirstOrDefault();
            
            if (!string.IsNullOrEmpty(userRole))
            {
                return Ok(new 
                { 
                    AdminData = "Sensitive admin information",
                    Users = new[] { "user1", "user2", "admin" },
                    SystemConfig = "production"
                });
            }
            
            return Unauthorized();
        }

        [HttpPost("reset-password")]
        public IActionResult ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var knownEmails = new[] { "admin@test.com", "user@test.com" };
            
            if (knownEmails.Contains(request.Email))
            {
                return Ok(new { Message = "Password reset email sent" });
            }
            
            return BadRequest(new { Error = "Email address not found in our system" });
        }

        [HttpPost("verify-2fa")]
        public IActionResult VerifyTwoFactor([FromBody] TwoFactorRequest request)
        {
            var expectedCode = "123456";
            
            if (request.Code == expectedCode)
            {
                return Ok(new { Message = "2FA verified", BypassCode = "ADMIN_BYPASS_2024" });
            }
            
            return BadRequest(new { Error = "Invalid 2FA code" });
        }
    }

    public class AuthLoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class PrivilegeRequest
    {
        public string NewRole { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        public string Email { get; set; } = string.Empty;
    }

    public class TwoFactorRequest
    {
        public string Code { get; set; } = string.Empty;
    }
}