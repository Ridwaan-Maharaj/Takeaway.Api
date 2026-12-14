using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<AppSettings> Settings => Set<AppSettings>();
    public DbSet<DailyCounter> DailyCounters => Set<DailyCounter>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<GlobalExtra> GlobalExtras => Set<GlobalExtra>();


    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Staff>(e =>
        {
            e.ToTable("staff");
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200);
            e.HasIndex(x => x.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
            e.Property(x => x.Role).HasMaxLength(10).IsRequired();
            e.ToTable(t => t.HasCheckConstraint("ck_staff_role",
                "[Role] IN ('staff','admin')"));
        });

        b.Entity<Shift>(e =>
        {
            e.ToTable("shifts");
            e.HasKey(x => x.Id);
            e.Property(x => x.OpeningFloat).HasColumnType("decimal(10,2)"); // Add this
            e.Property(x => x.ClosingCash).HasColumnType("decimal(10,2)");  // Add this
        });

        b.Entity<Category>(e =>
        {
            e.ToTable("categories");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });

        b.Entity<MenuItem>(e =>
        {
            e.ToTable("menu_items");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");
            e.Property(x => x.ImagePath).HasMaxLength(500);
            e.HasIndex(x => new { x.CategoryId, x.SortOrder }).HasFilter("[ArchivedAt] IS NULL");

            // JSON Storage for Menu Extras
            e.OwnsMany(m => m.AvailableModifiers, b => {
                b.ToJson();
                b.Property(p => p.Price).HasColumnType("decimal(10,2)"); // Add this
            });


        });

        b.Entity<Order>(e =>
        {
            e.ToTable("orders");
            e.HasKey(x => x.Id);
            e.Property(x => x.ShortCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.Status).HasMaxLength(12).IsRequired();
            e.Property(x => x.Subtotal).HasColumnType("decimal(10,2)");
            e.Property(x => x.Total).HasColumnType("decimal(10,2)");
            e.HasIndex(x => new { x.BusinessDay, x.ShortCode }).IsUnique();
            e.HasIndex(x => x.Status).HasFilter("[Status] IN ('new','ready')");
            e.HasIndex(x => x.CreatedAt).IsDescending();

            // NO OwnsMany HERE!
            e.HasMany(x => x.Items).WithOne().HasForeignKey(i => i.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t => t.HasCheckConstraint("ck_orders_status",
                "[Status] IN ('new','ready','collected','cancelled')"));
        });

        b.Entity<OrderItem>(e =>
        {
            e.ToTable("order_items");
            e.HasKey(x => x.Id);
            e.Property(x => x.NameSnapshot).HasMaxLength(100).IsRequired();
            e.Property(x => x.UnitPrice).HasColumnType("decimal(10,2)");
            e.Property(x => x.LineTotal).HasColumnType("decimal(10,2)");
            e.Property(x => x.Notes).HasMaxLength(300);
            e.HasIndex(x => x.OrderId);

            // IT BELONGS HERE
            e.OwnsMany(o => o.SelectedModifiers, b => {
                b.ToJson();
                b.Property(p => p.Price).HasColumnType("decimal(10,2)"); // Add this
            });
        });

        b.Entity<AppSettings>(e =>
        {
            e.ToTable("settings", t => t.HasCheckConstraint("ck_settings_single", "[Id] = 1"));
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.StoreName).HasMaxLength(100);
            e.Property(x => x.Currency).HasMaxLength(3);
            e.Property(x => x.TaxRate).HasColumnType("decimal(5,4)");
        });

        b.Entity<DailyCounter>(e =>
        {
            e.ToTable("daily_counters");
            e.HasKey(x => x.Day);
        });

        // --- UPDATED INVENTORY CONFIGURATION ---
        b.Entity<InventoryItem>(e =>
        {
            e.ToTable("inventory_items");
            e.HasKey(x => x.Id);

            e.Property(x => x.ItemNumber).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.ItemNumber).IsUnique();

            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Category).HasMaxLength(50);
            e.Property(x => x.Supplier).HasMaxLength(100);

            e.Property(x => x.Barcode).HasMaxLength(50);
            e.HasIndex(x => x.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");

            e.Property(x => x.PurchasePrice).HasColumnType("decimal(10,2)");
            e.Property(x => x.SellingPrice).HasColumnType("decimal(10,2)");
            e.Property(x => x.OpeningStock).HasColumnType("decimal(10,2)");
            e.Property(x => x.QuantityInStock).HasColumnType("decimal(10,2)");
            e.Property(x => x.ReorderLevel).HasColumnType("decimal(10,2)");
            e.Property(x => x.ReorderQuantity).HasColumnType("decimal(10,2)");
        });
        b.Entity<GlobalExtra>(e =>
        {
            e.ToTable("global_extras");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");
        });
    }
}