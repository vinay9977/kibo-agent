using Microsoft.EntityFrameworkCore;
using KiboAgent.Api.Models;

namespace KiboAgent.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.Total).HasPrecision(18, 2);
            entity.Property(e => e.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);
            entity.Property(e => e.Items)
                  .HasColumnType("jsonb");
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                OrderId = "ORD-101",
                CustomerName = "Alice Johnson",
                Status = OrderStatus.Pending,
                Total = 124.99m,
                Items = new List<string> { "Wireless Mouse", "USB-C Hub", "Laptop Stand" }
            },
            new Order
            {
                OrderId = "ORD-102",
                CustomerName = "Bob Smith",
                Status = OrderStatus.Shipped,
                Total = 249.50m,
                Items = new List<string> { "Mechanical Keyboard", "Monitor Arm" }
            },
            new Order
            {
                OrderId = "ORD-103",
                CustomerName = "Carol Davis",
                Status = OrderStatus.Cancelled,
                Total = 89.00m,
                Items = new List<string> { "Webcam HD Pro" }
            },
            new Order
            {
                OrderId = "ORD-104",
                CustomerName = "Dan Wilson",
                Status = OrderStatus.Pending,
                Total = 432.75m,
                Items = new List<string> { "Standing Desk", "Desk Mat", "Cable Organizer" }
            },
            new Order
            {
                OrderId = "ORD-105",
                CustomerName = "Eva Martinez",
                Status = OrderStatus.Shipped,
                Total = 67.20m,
                Items = new List<string> { "Mouse Pad XL", "Screen Cleaner Kit" }
            }
        );
    }
}
