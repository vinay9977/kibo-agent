using KiboAgent.Api.Data;
using KiboAgent.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KiboAgent.Api.Services;

public interface IOrderService
{
    Task<Order?> GetOrderAsync(string orderId);
    Task<(bool Success, string Message)> CancelOrderAsync(string orderId);
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ILogger<OrderService> _logger;

    public OrderService(AppDbContext db, ILogger<OrderService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Order?> GetOrderAsync(string orderId)
    {
        var normalizedId = NormalizeOrderId(orderId);
        _logger.LogInformation("Fetching order {OrderId}", normalizedId);

        return await _db.Orders.FirstOrDefaultAsync(o => o.OrderId == normalizedId);
    }

    public async Task<(bool Success, string Message)> CancelOrderAsync(string orderId)
    {
        var normalizedId = NormalizeOrderId(orderId);
        _logger.LogInformation("Attempting to cancel order {OrderId}", normalizedId);

        var order = await _db.Orders.FirstOrDefaultAsync(o => o.OrderId == normalizedId);

        if (order is null)
            return (false, $"Order {normalizedId} was not found.");

        if (order.Status == OrderStatus.Cancelled)
            return (false, $"Order {normalizedId} is already cancelled.");

        if (order.Status == OrderStatus.Shipped)
            return (false, $"Order {normalizedId} has already been shipped and cannot be cancelled.");

        if (order.Status != OrderStatus.Pending)
            return (false, $"Order {normalizedId} cannot be cancelled. Only pending orders are eligible for cancellation.");

        order.Status = OrderStatus.Cancelled;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} cancelled successfully", normalizedId);
        return (true, $"Order {normalizedId} has been successfully cancelled.");
    }

    /// <summary>
    /// Normalizes order IDs so users can type "101", "#101", or "ORD-101" and all resolve correctly.
    /// </summary>
    private static string NormalizeOrderId(string orderId)
    {
        var cleaned = orderId.Trim().TrimStart('#');

        if (!cleaned.StartsWith("ORD-", StringComparison.OrdinalIgnoreCase))
            cleaned = $"ORD-{cleaned}";

        return cleaned.ToUpper();
    }
}
