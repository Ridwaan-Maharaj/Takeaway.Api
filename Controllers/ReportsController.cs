using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;

namespace Takeaway.Api.Controllers;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/reports")]
public class ReportsController(AppDbContext db) : ControllerBase
{
    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] ReportRequest req)
    {
        // Base query: only count collected or ready orders (ignore cancelled)
        var query = db.Orders.AsNoTracking()
            .Where(o => o.Status == "collected" || o.Status == "ready");

        if (req.StartDate.HasValue)
            query = query.Where(o => o.CreatedAt >= req.StartDate.Value);

        if (req.EndDate.HasValue)
            query = query.Where(o => o.CreatedAt <= req.EndDate.Value.AddDays(1).AddTicks(-1)); // End of day

        if (req.StaffId.HasValue && req.StaffId != Guid.Empty)
            query = query.Where(o => o.CreatedBy == req.StaffId.Value);

        var orders = await query.ToListAsync();

        var totalSales = orders.Sum(o => o.Total);
        var totalOrders = orders.Count;

        // Group by Day for the Chart
        var chartData = orders
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new ChartDataPoint(
                g.Key.ToString("MMM dd"),
                g.Sum(o => o.Total),
                g.Count()
            ))
            .OrderBy(x => x.Date)
            .ToList();

        // Group by Staff for the Breakdown
        var staffIds = orders.Select(o => o.CreatedBy).Distinct().ToList();
        var staffNames = await db.Staff.AsNoTracking()
            .Where(s => staffIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.FullName);

        var staffBreakdown = orders
            .GroupBy(o => o.CreatedBy)
            .Select(g => new StaffSalesData(
                staffNames.ContainsKey(g.Key) ? staffNames[g.Key] : "Unknown",
                g.Sum(o => o.Total),
                g.Count()
            ))
            .OrderByDescending(x => x.TotalSales)
            .ToList();

        return Ok(new ReportResponse(
            totalSales,
            totalOrders,
            totalOrders > 0 ? totalSales / totalOrders : 0,
            chartData,
            staffBreakdown
        ));
    }
}