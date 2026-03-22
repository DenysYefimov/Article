namespace ArticlesApp.Web.Services;

public class ApiClient
{
    public HttpClient HttpClient { get; }

    public ApiClient(HttpClient httpClient)
    {
        HttpClient = httpClient;
    }
}
