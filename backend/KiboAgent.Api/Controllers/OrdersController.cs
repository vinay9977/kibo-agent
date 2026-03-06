using KiboAgent.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace KiboAgent.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrder(string orderId)
    {
        var order = await _orderService.GetOrderAsync(orderId);
        return order is null ? NotFound(new { error = $"Order '{orderId}' not found." }) : Ok(order);
    }
}
