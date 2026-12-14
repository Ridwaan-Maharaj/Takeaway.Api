using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/shifts")]
public class ShiftsController(AppDbContext db) : ControllerBase
{
    [HttpGet("current")]
    public async Task<IActionResult> Current()
    {
        var s = await db.Shifts.Where(x => x.ClosedAt == null)
            .OrderByDescending(x => x.OpenedAt).FirstOrDefaultAsync();
        return s is null ? NoContent() : Ok(await ToDto(s));
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int take = 30)
    {
        var rows = await db.Shifts
            .OrderByDescending(s => s.OpenedAt).Take(take).ToListAsync();
        var dtos = new List<ShiftDto>();
        foreach (var s in rows) dtos.Add(await ToDto(s));
        return Ok(dtos);
    }

    [HttpPost]
    public async Task<IActionResult> Open(OpenShiftRequest req)
    {
        if (await db.Shifts.AnyAsync(s => s.ClosedAt == null))
            return Conflict(new { message = "A shift is already open." });

        var staffId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var s = new Shift
        {
            OpenedBy = staffId,
            OpeningFloat = req.OpeningFloat,
            Notes = req.Notes,
        };
        db.Shifts.Add(s);
        await db.SaveChangesAsync();
        return Ok(await ToDto(s));
    }

    [HttpPatch("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, CloseShiftRequest req)
    {
        var s = await db.Shifts.FirstOrDefaultAsync(x => x.Id == id && x.ClosedAt == null);
        if (s is null) return NotFound();
        s.ClosedAt = DateTimeOffset.UtcNow;
        s.ClosedBy = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        s.ClosingCash = req.ClosingCash;
        if (req.Notes is not null) s.Notes = req.Notes;
        await db.SaveChangesAsync();
        return Ok(await ToDto(s));
    }

    private async Task<ShiftDto> ToDto(Shift s)
    {
        var agg = await db.Orders
            .Where(o => o.ShiftId == s.Id && o.Status != "cancelled")
            .GroupBy(o => 1)
            .Select(g => new { Count = g.Count(), Total = g.Sum(x => x.Total) })
            .FirstOrDefaultAsync();
        return new ShiftDto(s.Id, s.OpenedBy, s.ClosedBy, s.OpenedAt, s.ClosedAt,
            s.OpeningFloat, s.ClosingCash, s.Notes,
            agg?.Count ?? 0, agg?.Total ?? 0m);
    }
}