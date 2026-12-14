using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;
using Takeaway.Api.Entities;
using Takeaway.Api.Services;

namespace Takeaway.Api.Controllers;

[ApiController]
[Route("api/menu")]
public class MenuController(AppDbContext db, ImageStorageService images) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetMenu()
    {
        var cats = await db.Categories.AsNoTracking()
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.SortOrder, c.Active))
            .ToListAsync();

        var items = await db.MenuItems.AsNoTracking() // <-- ADD THIS
            .OrderBy(m => m.SortOrder).ThenBy(m => m.Name)
            // FIXED: Added AvailableModifiers and SendToKitchen here
            .Select(m => new MenuItemDto(
                m.Id, m.CategoryId, m.Name, m.Description, m.Price,
                m.ImagePath, m.Available, m.SortOrder,
                m.AvailableModifiers, m.SendToKitchen))
            .ToListAsync();

        return Ok(new { categories = cats, items });
    }

    [HttpPost("items")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> CreateItem(MenuItemUpsertRequest req)
    {
        var item = new MenuItem
        {
            CategoryId = req.CategoryId,
            Name = req.Name,
            Description = req.Description,
            Price = req.Price,
            Available = req.Available,
            SortOrder = req.SortOrder,
            AvailableModifiers = req.AvailableModifiers ?? new(),
            SendToKitchen = req.SendToKitchen
        };
        db.MenuItems.Add(item);
        await db.SaveChangesAsync();
        return Ok(ToDto(item));
    }

    [HttpPut("items/{id:guid}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateItem(Guid id, MenuItemUpsertRequest req)
    {
        var item = await db.MenuItems.FindAsync(id);
        if (item is null) return NotFound();

        item.CategoryId = req.CategoryId;
        item.Name = req.Name;
        item.Description = req.Description;
        item.Price = req.Price;
        item.Available = req.Available;
        item.SortOrder = req.SortOrder;
        item.UpdatedAt = DateTimeOffset.UtcNow;

        // FIXED: Added the missing 'item.' and semicolons
        item.AvailableModifiers = req.AvailableModifiers ?? new();
        item.SendToKitchen = req.SendToKitchen;

        await db.SaveChangesAsync();
        return Ok(ToDto(item));
    }

    [HttpDelete("items/{id:guid}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> ArchiveItem(Guid id)
    {
        var item = await db.MenuItems.FindAsync(id);
        if (item is null) return NotFound();
        item.ArchivedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("items/{id:guid}/image")]
    [Authorize(Roles = "admin")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile file)
    {
        var item = await db.MenuItems.FindAsync(id);
        if (item is null) return NotFound();
        try
        {
            images.Delete(item.ImagePath);
            item.ImagePath = await images.SaveAsync(item.Name, file, HttpContext.RequestAborted);
            await db.SaveChangesAsync();
            return Ok(new { imagePath = item.ImagePath });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("items/{id:guid}/image")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteImage(Guid id)
    {
        var item = await db.MenuItems.FindAsync(id);
        if (item is null) return NotFound();
        images.Delete(item.ImagePath);
        item.ImagePath = null;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("categories")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> CreateCategory(CategoryUpsertRequest req)
    {
        var c = new Category { Name = req.Name, SortOrder = req.SortOrder, Active = req.Active };
        db.Categories.Add(c);
        await db.SaveChangesAsync();
        return Ok(new CategoryDto(c.Id, c.Name, c.SortOrder, c.Active));
    }

    [HttpPut("categories/{id:guid}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateCategory(Guid id, CategoryUpsertRequest req)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound();
        c.Name = req.Name; c.SortOrder = req.SortOrder; c.Active = req.Active;
        await db.SaveChangesAsync();
        return Ok(new CategoryDto(c.Id, c.Name, c.SortOrder, c.Active));
    }
    [HttpDelete("categories/{id:guid}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        // Check if there are items in this category
        var hasItems = await db.MenuItems.AnyAsync(m => m.CategoryId == id && m.ArchivedAt == null);
        if (hasItems)
            return BadRequest(new { message = "Cannot delete category because it has items. Delete the items first." });

        db.Categories.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // FIXED: Added AvailableModifiers and SendToKitchen to the DTO mapper
    private static MenuItemDto ToDto(MenuItem m) => new(
        m.Id, m.CategoryId, m.Name, m.Description, m.Price,
        m.ImagePath, m.Available, m.SortOrder,
        m.AvailableModifiers, m.SendToKitchen);
}