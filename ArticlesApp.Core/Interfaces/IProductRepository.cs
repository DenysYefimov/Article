using ArticlesApp.Core.Models;

namespace ArticlesApp.Core.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task UpsertRangeAsync(List<Product> products);
}
