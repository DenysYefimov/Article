using ArticlesApp.Core.DTOs;
using ArticlesApp.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ArticlesApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _service;

    public ArticlesController(IArticleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ArticleDto>>> GetAll([FromQuery] ArticleFilterDto filter)
    {
        var result = await _service.GetAllAsync(filter);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ArticleDto>> GetById(int id)
    {
        var article = await _service.GetByIdAsync(id);
        if (article == null) return NotFound();
        return Ok(article);
    }

    [HttpPost]
    public async Task<ActionResult<ArticleDto>> Create(CreateArticleDto dto)
    {
        var article = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = article.Id }, article);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ArticleDto>> Update(int id, UpdateArticleDto dto)
    {
        var article = await _service.UpdateAsync(id, dto);
        if (article == null) return NotFound();
        return Ok(article);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
