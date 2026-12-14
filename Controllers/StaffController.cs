using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Controllers;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/staff")]
public class StaffController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List() =>
        Ok(await db.Staff.OrderBy(s => s.FullName)
            // FIXED: Added s.Station and s.Active
            .Select(s => new StaffDto(s.Id, s.FullName, s.Email, s.Role, s.Station, s.Active))
            .ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateStaffRequest req)
    {
        if (req.Role is not ("staff" or "admin"))
            return BadRequest(new { message = "Role must be 'staff' or 'admin'." });
        if (string.IsNullOrWhiteSpace(req.Pin) || req.Pin.Length < 4)
            return BadRequest(new { message = "PIN must be at least 4 characters." });

        var s = new Staff
        {
            FullName = req.FullName,
            Email = req.Email,
            Role = req.Role,
            Station = req.Station, // <-- ADDED
            PinHash = BCrypt.Net.BCrypt.HashPassword(req.Pin),
        };
        db.Staff.Add(s);
        await db.SaveChangesAsync();

        // FIXED: Added s.Station and s.Active
        return Ok(new StaffDto(s.Id, s.FullName, s.Email, s.Role, s.Station, s.Active));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateStaffRequest req)
    {
        var s = await db.Staff.FindAsync(id);
        if (s is null) return NotFound();

        s.FullName = req.FullName;
        s.Email = req.Email;
        s.Role = req.Role;
        s.Station = req.Station; // <-- ADDED
        s.Active = req.Active;

        await db.SaveChangesAsync();

        // FIXED: Added s.Station and s.Active
        return Ok(new StaffDto(s.Id, s.FullName, s.Email, s.Role, s.Station, s.Active));
    }

    [HttpPost("{id:guid}/reset-pin")]
    public async Task<IActionResult> ResetPin(Guid id, ResetPinRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.NewPin) || req.NewPin.Length < 4)
            return BadRequest(new { message = "PIN must be at least 4 characters." });
        var s = await db.Staff.FindAsync(id);
        if (s is null) return NotFound();
        s.PinHash = BCrypt.Net.BCrypt.HashPassword(req.NewPin);
        await db.SaveChangesAsync();
        return NoContent();
    }
}