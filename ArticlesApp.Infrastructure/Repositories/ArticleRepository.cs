using ArticlesApp.Core.DTOs;
using ArticlesApp.Core.Interfaces;
using ArticlesApp.Core.Models;
using ArticlesApp.Infrastructure.Constants;
using ArticlesApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArticlesApp.Infrastructure.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly AppDbContext _context;

    public ArticleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Article>> GetAllAsync(ArticleFilterDto filter)
    {
        var query = _context.Articles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Tag))
            query = query.Where(a => a.Tag == filter.Tag);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(a => a.Title.Contains(filter.Search));

        var totalCount = await query.CountAsync();

        query = filter.SortBy?.ToLower() switch
        {
            SortConstants.TitleField => filter.IsSortByAsc ? query.OrderBy(a => a.Title) : query.OrderByDescending(a => a.Title),
            SortConstants.CreatedAtField => filter.IsSortByAsc ? query.OrderBy(a => a.CreatedAt) : query.OrderByDescending(a => a.CreatedAt),
            _ => query.OrderByDescending(a => a.CreatedAt)
        };

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Article>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _context.Articles.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Article> CreateAsync(Article article)
    {
        _context.Articles.Add(article);
        await _context.SaveChangesAsync();
        return article;
    }

    public async Task<Article?> UpdateAsync(int id, Article article)
    {
        var existing = await _context.Articles.FindAsync(id);
        if (existing == null) return null;

        existing.Title = article.Title;
        existing.Text = article.Text;
        existing.IsPublished = article.IsPublished;
        existing.Tag = article.Tag;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null) return false;

        _context.Articles.Remove(article);
        await _context.SaveChangesAsync();
        return true;
    }
}
