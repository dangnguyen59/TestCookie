using Microsoft.AspNetCore.Mvc;

namespace TestCookie.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Missing credentials" });
            }

            if (request.Email == "test@example.com" && request.Password == "123")
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false, // ✅ Use false for HTTP in dev
                    SameSite = SameSiteMode.Lax,
                    Path = "/",
                    Expires = DateTime.UtcNow.AddHours(1)
                    // ✅ No Domain → auto match request origin
                };

                Response.Cookies.Append("token", "sample-token", cookieOptions);
                return Ok(new { message = "Login successful" });
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // hoặc IsProduction()
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = DateTime.UtcNow.AddDays(-1) // ✅ xóa cookie
            };

            Response.Cookies.Append("token", "", cookieOptions);
            return Ok(new { message = "Logged out" });
        }

        [HttpGet("test-auth")]
        public IActionResult TestAuth()
        {
            var token = Request.Cookies["token"];
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "No token" });

            return Ok(new { message = "Token valid", token });
        }
    }

    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}