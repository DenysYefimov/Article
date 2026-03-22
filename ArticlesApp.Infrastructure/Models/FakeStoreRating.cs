using System.Text.Json.Serialization;

namespace ArticlesApp.Infrastructure.Models;

internal class FakeStoreRating
{
    [JsonPropertyName("rate")]
    public double Rate { get; set; }

    [JsonPropertyName("count")]
    public int Count { get; set; }
}
