using ArticlesApp.Core.Constants;

namespace ArticlesApp.Core.DTOs;

public class ArticleFilterDto
{
    public string? Tag { get; set; }
    public string? Search { get; set; }
    public string SortBy { get; set; } = AppConstants.DefaultSortBy;
    public bool IsSortByAsc { get; set; }
    public int Page { get; set; } = AppConstants.DefaultPage;
    public int PageSize { get; set; } = AppConstants.DefaultPageSize;
}
