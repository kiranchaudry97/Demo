using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Demo.Web.Controllers;

// AuthController (demo): uitgeeft JWT-tokens voor test/admin-doeleinden.
// Korte uitleg (NL):
// - Alleen bedoeld voor development/testing. Gebruik in productie een echte Identity Provider.
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("token")]
    public IActionResult Token()
    {
        var key = _config["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_SIGNING_KEY");
        var issuer = _config["Jwt:Issuer"] ?? "demo";
        var audience = _config["Jwt:Audience"] ?? "demo_clients";
        if (string.IsNullOrEmpty(key))
            return BadRequest(new { message = "JWT signing key not configured" });

        var claims = new[] {
            new Claim(ClaimTypes.Name, "demo-admin"),
            new Claim(ClaimTypes.Role, "admin")
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.UtcNow.AddHours(1), signingCredentials: creds);
        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new { token = jwt });
    }
}
