using AutoMapper;
using ArticlesApp.Core.DTOs;
using ArticlesApp.Core.Interfaces;
using ArticlesApp.Core.Models;

namespace ArticlesApp.Infrastructure.Services;

public class ArticleService : IArticleService
{
    private readonly IArticleRepository _repository;
    private readonly IMapper _mapper;

    public ArticleService(IArticleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ArticleDto>> GetAllAsync(ArticleFilterDto filter)
    {
        var result = await _repository.GetAllAsync(filter);
        return new PagedResult<ArticleDto>
        {
            Items = _mapper.Map<List<ArticleDto>>(result.Items),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<ArticleDto?> GetByIdAsync(int id)
    {
        var article = await _repository.GetByIdAsync(id);
        return article == null ? null : _mapper.Map<ArticleDto>(article);
    }

    public async Task<ArticleDto> CreateAsync(CreateArticleDto dto)
    {
        var article = _mapper.Map<Article>(dto);
        article.CreatedAt = DateTime.UtcNow;
        var created = await _repository.CreateAsync(article);
        return _mapper.Map<ArticleDto>(created);
    }

    public async Task<ArticleDto?> UpdateAsync(int id, UpdateArticleDto dto)
    {
        var article = _mapper.Map<Article>(dto);
        var updated = await _repository.UpdateAsync(id, article);
        return updated == null ? null : _mapper.Map<ArticleDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}
