using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/extras")]
public class ExtrasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await db.GlobalExtras.AsNoTracking().OrderBy(e => e.Name).ToListAsync());
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(GlobalExtra req)
    {
        var extra = new GlobalExtra { Name = req.Name, Price = req.Price };
        db.GlobalExtras.Add(extra);
        await db.SaveChangesAsync();
        return Ok(extra);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var extra = await db.GlobalExtras.FindAsync(id);
        if (extra is null) return NotFound();
        db.GlobalExtras.Remove(extra);
        await db.SaveChangesAsync();
        return NoContent();
    }
}