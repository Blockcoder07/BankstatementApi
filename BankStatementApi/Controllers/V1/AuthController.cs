using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BankStatementApi.Controllers.V1;

/// <summary>
/// Dev-only token endpoint. Remove before deploying to production.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("token")]
    public IActionResult GenerateToken()
    {
        if (!Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")!
                .Equals("Development", StringComparison.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        var jwt = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["SecretKey"]!));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, "vishal.kumar"),
            new Claim(JwtRegisteredClaimNames.Email, "vishal.kumar@test.com"),
            new Claim("accountId", "A1B2C3D4-E5F6-7890-ABCD-EF1234567890")
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
}
