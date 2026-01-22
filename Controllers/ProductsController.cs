using Grocery.Data;
using Grocery.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Grocery.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly ProductRepository _repo;

    public ProductsController(AppDbContext context)
    {
        _repo = new ProductRepository(context);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _repo.GetAllAsync());
    }
}
