using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Data;

public static class DbSeeder
{
    public const string DefaultAdminPin = "1234";

    public static async Task SeedAsync(AppDbContext db)
    {
        if (!await db.Staff.AnyAsync())
        {
            db.Staff.Add(new Staff
            {
                FullName = "Admin",
                Role = "admin",
                PinHash = BCrypt.Net.BCrypt.HashPassword(DefaultAdminPin),
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Settings.AnyAsync())
        {
            db.Settings.Add(new AppSettings());
            await db.SaveChangesAsync();
        }
    }
}