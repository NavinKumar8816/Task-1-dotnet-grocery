using Grocery.Data;
using Grocery.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grocery.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;

    public OrdersController(AppDbContext context)
    {
        _service = new OrderService(context);
    }

    [HttpPost]
    public async Task<IActionResult> Post(int productId, int quantity)
    {
        var result = await _service.PlaceOrder(productId, quantity);
        return Ok(result);
    }
}
