using FluentAssertions;
using Xunit;
using KiboAgent.Api.Data;
using KiboAgent.Api.Models;
using KiboAgent.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace KiboAgent.Tests;

public class OrderServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        SeedTestData();

        var logger = new Mock<ILogger<OrderService>>();
        _sut = new OrderService(_db, logger.Object);
    }

    private void SeedTestData()
    {
        _db.Orders.AddRange(
            new Order
            {
                OrderId = "ORD-101",
                CustomerName = "Alice Johnson",
                Status = OrderStatus.Pending,
                Total = 124.99m,
                Items = new List<string> { "Wireless Mouse", "USB-C Hub" }
            },
            new Order
            {
                OrderId = "ORD-102",
                CustomerName = "Bob Smith",
                Status = OrderStatus.Shipped,
                Total = 249.50m,
                Items = new List<string> { "Mechanical Keyboard" }
            },
            new Order
            {
                OrderId = "ORD-103",
                CustomerName = "Carol Davis",
                Status = OrderStatus.Cancelled,
                Total = 89.00m,
                Items = new List<string> { "Webcam HD Pro" }
            }
        );
        _db.SaveChanges();
    }

    // --- GetOrder Tests ---

    [Fact]
    public async Task GetOrder_WithValidId_ReturnsOrder()
    {
        var order = await _sut.GetOrderAsync("ORD-101");

        order.Should().NotBeNull();
        order!.OrderId.Should().Be("ORD-101");
        order.CustomerName.Should().Be("Alice Johnson");
        order.Status.Should().Be(OrderStatus.Pending);
    }

    [Theory]
    [InlineData("101")]
    [InlineData("#101")]
    [InlineData("ORD-101")]
    [InlineData("ord-101")]
    public async Task GetOrder_NormalizesVariousIdFormats(string input)
    {
        var order = await _sut.GetOrderAsync(input);
        order.Should().NotBeNull();
        order!.OrderId.Should().Be("ORD-101");
    }

    [Fact]
    public async Task GetOrder_WithNonExistentId_ReturnsNull()
    {
        var order = await _sut.GetOrderAsync("ORD-999");
        order.Should().BeNull();
    }

    // --- CancelOrder Tests ---

    [Fact]
    public async Task CancelOrder_PendingOrder_Succeeds()
    {
        var (success, message) = await _sut.CancelOrderAsync("ORD-101");

        success.Should().BeTrue();
        message.Should().Contain("successfully cancelled");

        var order = await _db.Orders.FindAsync("ORD-101");
        order!.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public async Task CancelOrder_ShippedOrder_Fails()
    {
        var (success, message) = await _sut.CancelOrderAsync("ORD-102");

        success.Should().BeFalse();
        message.Should().Contain("shipped");
        message.Should().Contain("cannot be cancelled");
    }

    [Fact]
    public async Task CancelOrder_AlreadyCancelled_Fails()
    {
        var (success, message) = await _sut.CancelOrderAsync("ORD-103");

        success.Should().BeFalse();
        message.Should().Contain("already cancelled");
    }

    [Fact]
    public async Task CancelOrder_NonExistentOrder_Fails()
    {
        var (success, message) = await _sut.CancelOrderAsync("ORD-999");

        success.Should().BeFalse();
        message.Should().Contain("not found");
    }

    [Fact]
    public async Task CancelOrder_NormalizesIdFormat()
    {
        var (success, _) = await _sut.CancelOrderAsync("101");

        success.Should().BeTrue();

        var order = await _db.Orders.FindAsync("ORD-101");
        order!.Status.Should().Be(OrderStatus.Cancelled);
    }

    public void Dispose() => _db.Dispose();
}
