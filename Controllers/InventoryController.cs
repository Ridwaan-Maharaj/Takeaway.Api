using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/inventory")]
public class InventoryController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await db.InventoryItems.OrderBy(i => i.Name).ToListAsync();
        return Ok(items);
    }

    public record CreateItemRequest(
        string ItemNumber, string Name, string Category, string Supplier, string? Barcode,
        decimal PurchasePrice, decimal SellingPrice, decimal OpeningStock,
        decimal ReorderLevel, decimal ReorderQuantity);

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(CreateItemRequest req)
    {
        var item = new InventoryItem
        {
            ItemNumber = req.ItemNumber,
            Name = req.Name,
            Category = req.Category,
            Supplier = req.Supplier,
            Barcode = req.Barcode,
            PurchasePrice = req.PurchasePrice,
            SellingPrice = req.SellingPrice,
            OpeningStock = req.OpeningStock,
            QuantityInStock = req.OpeningStock, // <-- Sets current stock to opening
            ReorderLevel = req.ReorderLevel,
            ReorderQuantity = req.ReorderQuantity
        };
        db.InventoryItems.Add(item);
        await db.SaveChangesAsync();
        return Ok(item);
    }

    public record AdjustStockRequest(decimal Adjustment); // e.g. +10 or -5

    [HttpPatch("{id:guid}/adjust")]
    public async Task<IActionResult> AdjustStock(Guid id, AdjustStockRequest req)
    {
        var item = await db.InventoryItems.FindAsync(id);
        if (item is null) return NotFound();

        // CHANGED: QuantityOnHand to QuantityInStock
        item.QuantityInStock += req.Adjustment;
        item.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpGet("scan/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var item = await db.InventoryItems.FirstOrDefaultAsync(i => i.Barcode == barcode);
        if (item is null) return NotFound(new { message = "Item not found" });
        return Ok(item);
    }
}