using ArticlesApp.Core.Models;
using ArticlesApp.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;

namespace ArticlesApp.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Title).IsRequired().HasMaxLength(DbConstants.ArticleTitleMaxLength);
            entity.Property(a => a.Text).IsRequired();
            entity.Property(a => a.Tag).HasMaxLength(DbConstants.ArticleTagMaxLength);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedNever();
            entity.Property(p => p.Title).IsRequired().HasMaxLength(DbConstants.ProductTitleMaxLength);
            entity.Property(p => p.Description).IsRequired();
            entity.Property(p => p.Category).HasMaxLength(DbConstants.ProductCategoryMaxLength);
            entity.Property(p => p.Image).HasMaxLength(DbConstants.ProductImageMaxLength);
            entity.Property(p => p.Price).HasColumnType(DbConstants.ProductPriceColumnType);
            entity.OwnsOne(p => p.Rating, r =>
            {
                r.Property(x => x.Rate).HasColumnName(DbConstants.RatingRateColumnName);
                r.Property(x => x.Count).HasColumnName(DbConstants.RatingCountColumnName);
            });
        });
    }
}
