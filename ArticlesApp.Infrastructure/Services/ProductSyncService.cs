using System.Net.Http.Json;
using ArticlesApp.Core.Interfaces;
using ArticlesApp.Core.Models;
using ArticlesApp.Infrastructure.Constants;
using ArticlesApp.Infrastructure.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ArticlesApp.Infrastructure.Services;

public class ProductSyncService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ProductSyncService> _logger;

    public ProductSyncService(
        IServiceScopeFactory scopeFactory,
        IHttpClientFactory httpClientFactory,
        ILogger<ProductSyncService> logger)
    {
        _scopeFactory = scopeFactory;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await SyncProducts(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromHours(DbConstants.ProductSyncIntervalHours));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await SyncProducts(stoppingToken);
        }
    }

    private async Task SyncProducts(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting product sync from FakeStore API...");

            var client = _httpClientFactory.CreateClient();
            var apiProducts = await client.GetFromJsonAsync<List<FakeStoreProduct>>(
                DbConstants.FakeStoreApiUrl, cancellationToken);

            if (apiProducts == null || apiProducts.Count == 0)
            {
                _logger.LogWarning("No products received from FakeStore API");
                return;
            }

            var products = apiProducts.Select(p => new Product
            {
                Id = p.Id,
                Title = p.Title,
                Price = p.Price,
                Description = p.Description,
                Category = p.Category,
                Image = p.Image,
                Rating = new Rating
                {
                    Rate = p.Rating.Rate,
                    Count = p.Rating.Count
                }
            }).ToList();

            using var scope = _scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
            await repository.UpsertRangeAsync(products);

            _logger.LogInformation("Product sync completed. {Count} products synced.", products.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing products from FakeStore API");
        }
    }
}
