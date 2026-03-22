using ArticlesApp.Core.Interfaces;
using ArticlesApp.Core.Models;
using ArticlesApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArticlesApp.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.AsNoTracking().ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task UpsertRangeAsync(List<Product> products)
    {
        foreach (var product in products)
        {
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null)
            {
                _context.Products.Add(product);
            }
            else
            {
                existing.Title = product.Title;
                existing.Price = product.Price;
                existing.Description = product.Description;
                existing.Category = product.Category;
                existing.Image = product.Image;
                existing.Rating.Rate = product.Rating.Rate;
                existing.Rating.Count = product.Rating.Count;
            }
        }
        await _context.SaveChangesAsync();
    }
}
