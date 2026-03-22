using System.Net.Http.Json;
using ArticlesApp.Core.DTOs;
using ArticlesApp.Web.Constants;
using ArticlesApp.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArticlesApp.Web.Controllers;

public class ProductsController : Controller
{
    private readonly HttpClient _httpClient;

    public ProductsController(ApiClient apiClient)
    {
        _httpClient = apiClient.HttpClient;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _httpClient.GetFromJsonAsync<List<ProductDto>>(ApiConstants.ProductsEndpoint);
        return View(products ?? new List<ProductDto>());
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _httpClient.GetFromJsonAsync<ProductDto>($"{ApiConstants.ProductsEndpoint}/{id}");

        if (product == null) return NotFound();
        return View(product);
    }
}
