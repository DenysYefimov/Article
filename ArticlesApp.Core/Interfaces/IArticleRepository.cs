using ArticlesApp.Core.DTOs;
using ArticlesApp.Core.Models;

namespace ArticlesApp.Core.Interfaces;

public interface IArticleRepository
{
    Task<PagedResult<Article>> GetAllAsync(ArticleFilterDto filter);
    Task<Article?> GetByIdAsync(int id);
    Task<Article> CreateAsync(Article article);
    Task<Article?> UpdateAsync(int id, Article article);
    Task<bool> DeleteAsync(int id);
}
