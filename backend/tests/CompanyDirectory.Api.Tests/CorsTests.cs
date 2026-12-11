using Microsoft.AspNetCore.Mvc.Testing;

namespace CompanyDirectory.Api.Tests;

public class CorsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string AngularDevOrigin = "http://localhost:4200";

    private readonly HttpClient _client;

    public CorsTests(WebApplicationFactory<Program> factory)
    {
        // HTTPS base address, like the Angular client, so UseHttpsRedirection does not interfere.
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }

    [Fact]
    public async Task Preflight_FromAngularDevOrigin_ReturnsAllowOriginHeader()
    {
        var response = await _client.SendAsync(CreatePreflightRequest(AngularDevOrigin));

        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values));
        Assert.Equal(AngularDevOrigin, Assert.Single(values));
    }

    [Fact]
    public async Task Preflight_FromOtherOrigin_DoesNotReturnAllowOriginHeader()
    {
        var response = await _client.SendAsync(CreatePreflightRequest("http://evil.example"));

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    private static HttpRequestMessage CreatePreflightRequest(string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/api/companies");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        return request;
    }
}
