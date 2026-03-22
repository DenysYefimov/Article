using ArticlesApp.Core.DTOs;

namespace ArticlesApp.Core.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
}
