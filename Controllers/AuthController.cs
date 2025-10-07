using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TechHiveUserAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class AuthController : ControllerBase
    {
    // 🔽 Add this constructor here
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }
    
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            // Simple hardcoded check — replace with real user validation
            if (model.Username == "admin" && model.Password == "password")
            {
               var secret = _config["Jwt:Key"];

if (string.IsNullOrEmpty(secret))
{
    throw new InvalidOperationException("JWT secret key is missing from configuration.");
}

var key = Encoding.UTF8.GetBytes(secret);


                var tokenHandler = new JwtSecurityTokenHandler();

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] {
                        new Claim(ClaimTypes.Name, model.Username)
                    }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var jwt = tokenHandler.WriteToken(token);

                return Ok(new { token = jwt });
            }

            return Unauthorized(new { error = "Invalid credentials." });
        }
    }

    public class LoginModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
    
}
