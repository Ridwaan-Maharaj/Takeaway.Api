using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;
using Takeaway.Api.Services;

namespace Takeaway.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AppDbContext db, JwtService jwt) : ControllerBase
{
    [HttpGet("staff")]
    public async Task<IActionResult> ListForLogin()
    {
        // Pre-login: only names, no sensitive info
        var rows = await db.Staff
            .Where(s => s.Active)
            .OrderBy(s => s.FullName)
            .Select(s => new { s.Id, s.FullName })
            .ToListAsync();
        return Ok(rows);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var s = await db.Staff.FirstOrDefaultAsync(x => x.Id == req.StaffId && x.Active);
        if (s is null || !BCrypt.Net.BCrypt.Verify(req.Pin, s.PinHash))
            return Unauthorized(new { message = "Invalid PIN." });

        return Ok(new LoginResponse(jwt.Issue(s), s.Id, s.FullName, s.Role, s.Station));
    }

    [Authorize]
    [HttpPost("change-pin")]
    public async Task<IActionResult> ChangePin(ChangePinRequest req)
    {
        var id = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var s = await db.Staff.FindAsync(id);
        if (s is null) return Unauthorized();
        if (!BCrypt.Net.BCrypt.Verify(req.CurrentPin, s.PinHash))
            return BadRequest(new { message = "Current PIN is wrong." });
        if (string.IsNullOrWhiteSpace(req.NewPin) || req.NewPin.Length < 4)
            return BadRequest(new { message = "New PIN must be at least 4 characters." });

        s.PinHash = BCrypt.Net.BCrypt.HashPassword(req.NewPin);
        await db.SaveChangesAsync();
        return NoContent();
    }
}