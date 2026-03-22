namespace ArticlesApp.Core.DTOs;

public class UpdateArticleDto
{
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public string? Tag { get; set; }
}
