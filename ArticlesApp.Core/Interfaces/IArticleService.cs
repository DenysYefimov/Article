using ArticlesApp.Core.DTOs;

namespace ArticlesApp.Core.Interfaces;

public interface IArticleService
{
    Task<PagedResult<ArticleDto>> GetAllAsync(ArticleFilterDto filter);
    Task<ArticleDto?> GetByIdAsync(int id);
    Task<ArticleDto> CreateAsync(CreateArticleDto dto);
    Task<ArticleDto?> UpdateAsync(int id, UpdateArticleDto dto);
    Task<bool> DeleteAsync(int id);
}
