using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Services;

public class JwtService(IConfiguration cfg)
{
    public string Issue(Staff s)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, s.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier,   s.Id.ToString()),
            new Claim(ClaimTypes.Name,             s.FullName),
            new Claim(ClaimTypes.Role,             s.Role),
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: cfg["Jwt:Issuer"],
            claims: claims,
            expires: DateTime.UtcNow.AddYears(10),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}