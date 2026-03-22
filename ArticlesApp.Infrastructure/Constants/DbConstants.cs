namespace ArticlesApp.Infrastructure.Constants;

public static class DbConstants
{
    public const int ArticleTitleMaxLength = 200;
    public const int ArticleTagMaxLength = 50;
    public const int ProductTitleMaxLength = 500;
    public const int ProductCategoryMaxLength = 100;
    public const int ProductImageMaxLength = 500;
    public const string ProductPriceColumnType = "decimal(10,2)";
    public const string RatingRateColumnName = "RatingRate";
    public const string RatingCountColumnName = "RatingCount";
    public const string ConnectionStringKey = "DefaultConnection";
    public const int ProductSyncIntervalHours = 24;
    public const string FakeStoreApiUrl = "https://fakestoreapi.com/products";
}
