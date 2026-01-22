using Grocery.Data;
using Grocery.Models;
using Microsoft.EntityFrameworkCore;

namespace Grocery.Repositories;

public class ProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }
}
