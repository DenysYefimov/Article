using ArticlesApp.Core.Interfaces;
using ArticlesApp.Infrastructure.Constants;
using ArticlesApp.Infrastructure.Data;
using ArticlesApp.Infrastructure.Mappings;
using ArticlesApp.Infrastructure.Repositories;
using ArticlesApp.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace ArticlesApp.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DbConstants.ConnectionStringKey);
        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // AutoMapper
        services.AddAutoMapper(typeof(MappingProfile));

        // Repositories
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        // Services
        services.AddScoped<IArticleService, ArticleService>();
        services.AddScoped<IProductService, ProductService>();

        // HttpClient for product sync
        services.AddHttpClient();

        // Background product sync
        services.AddHostedService<ProductSyncService>();

        return services;
    }
}
