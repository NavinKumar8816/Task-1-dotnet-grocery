using Grocery.Data;
using Grocery.Models;
using Grocery.Repositories;

namespace Grocery.Services;

public class OrderService
{
    private readonly AppDbContext _context;
    private readonly ProductRepository _productRepo;
    private readonly OrderRepository _orderRepo;

    public OrderService(AppDbContext context)
    {
        _context = context;
        _productRepo = new ProductRepository(context);
        _orderRepo = new OrderRepository(context);
    }

    public async Task<string> PlaceOrder(int productId, int quantity)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var product = await _productRepo.GetByIdAsync(productId);
        if (product == null)
            return "Product not found";

        if (product.Stock < quantity)
            return "Insufficient stock";

        product.Stock -= quantity;

        var order = new Order
        {
            ProductId = productId,
            Quantity = quantity,
            TotalPrice = product.Price * quantity,
            CreatedAt = DateTime.UtcNow
        };

        _productRepo.Update(product);
        await _orderRepo.AddAsync(order);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return "Order placed successfully";
    }
}
