using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;

namespace Takeaway.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/settings")]
public class SettingsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var s = await db.Settings.FirstAsync();
        return Ok(new SettingsDto(s.StoreName, s.Currency, s.TaxRate, s.TaxInclusive, s.ReceiptFooter));
    }

    [HttpPut]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Update(SettingsDto req)
    {
        var s = await db.Settings.FirstAsync();
        s.StoreName = req.StoreName; s.Currency = req.Currency;
        s.TaxRate = req.TaxRate; s.TaxInclusive = req.TaxInclusive;
        s.ReceiptFooter = req.ReceiptFooter;
        s.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }
}