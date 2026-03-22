using System.Net.Http.Json;
using ArticlesApp.Core.DTOs;
using ArticlesApp.Web.Constants;
using ArticlesApp.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArticlesApp.Web.Controllers;

public class ArticlesController : Controller
{
    private readonly HttpClient _httpClient;

    public ArticlesController(ApiClient apiClient)
    {
        _httpClient = apiClient.HttpClient;
    }

    public async Task<IActionResult> Index(string? tag, string? search, string? sortBy, bool isSortByAsc = false, int page = 1)
    {
        var url = $"{ApiConstants.ArticlesEndpoint}?page={page}&pageSize={ApiConstants.DefaultPageSize}";
        if (!string.IsNullOrWhiteSpace(tag)) url += $"&tag={Uri.EscapeDataString(tag)}";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&search={Uri.EscapeDataString(search)}";
        if (!string.IsNullOrWhiteSpace(sortBy)) url += $"&sortBy={Uri.EscapeDataString(sortBy)}";
        if (isSortByAsc) url += "&isSortByAsc=true";

        var result = await _httpClient.GetFromJsonAsync<PagedResult<ArticleDto>>(url);

        ViewBag.CurrentTag = tag;
        ViewBag.CurrentSearch = search;
        ViewBag.CurrentPage = page;
        ViewBag.CurrentSortBy = sortBy;
        ViewBag.IsSortByAsc = isSortByAsc;

        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var article = await _httpClient.GetFromJsonAsync<ArticleDto>($"{ApiConstants.ArticlesEndpoint}/{id}");

        if (article == null) return NotFound();
        return View(article);
    }
}
