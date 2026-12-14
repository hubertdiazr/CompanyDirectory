using System.Net;
using System.Net.Http.Json;
using System.Text;
using CompanyDirectory.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CompanyDirectory.Api.Tests.Controllers;

/// <summary>
/// End-to-end API tests: real HTTP requests against the whole application running in memory.
/// </summary>
public class CompaniesControllerTests : IDisposable
{
    private const string HttpUrlMessage =
        "Website URL must be a valid absolute URL starting with http:// or https:// (e.g., https://www.example.com).";

    // A new application per test (xUnit creates a new instance of this class per test),
    // so every test starts with an empty in-memory repository.
    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;

    public CompaniesControllerTests()
    {
        // HTTPS base address so UseHttpsRedirection does not interfere.
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task Post_ValidCompany_Returns201WithLocationAndBody()
    {
        var response = await PostCompanyAsync("Acme", "https://www.acme.com");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("/api/companies/1", response.Headers.Location?.AbsolutePath);
        var company = await response.Content.ReadFromJsonAsync<CompanyResponse>();
        Assert.Equal(new CompanyResponse(1, "Acme", "https://www.acme.com"), company);
    }

    [Fact]
    public async Task Post_ValuesWithSpaces_StoresTrimmedValues()
    {
        var response = await PostCompanyAsync("  Acme  ", " https://www.acme.com ");

        var company = await response.Content.ReadFromJsonAsync<CompanyResponse>();
        Assert.Equal(new CompanyResponse(1, "Acme", "https://www.acme.com"), company);
    }

    [Theory]
    [InlineData(null, "https://www.acme.com", "name", "Company name is required.")]
    [InlineData("   ", "https://www.acme.com", "name", "Company name is required.")]
    [InlineData("Ac", "https://www.acme.com", "name", "Company name must be at least 3 characters long.")]
    [InlineData("Acme", null, "websiteUrl", "Website URL is required.")]
    [InlineData("Acme", "ftp://acme.com", "websiteUrl", HttpUrlMessage)]
    [InlineData("Acme", "acme.com", "websiteUrl", HttpUrlMessage)]
    [InlineData("Acme", "https://www.example.com", "websiteUrl",
        "The company name 'Acme' does not match the website domain 'example.com'.")]
    public async Task Post_InvalidCompany_Returns400WithCamelCaseFieldError(
        string? name, string? websiteUrl, string expectedField, string expectedMessage)
    {
        var response = await PostCompanyAsync(name, websiteUrl);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains(expectedMessage, problem!.Errors[expectedField]);
    }

    [Fact]
    public async Task Post_InvalidCompany_StoresNothing()
    {
        await PostCompanyAsync("Acme", "https://www.example.com");

        var companies = await _client.GetFromJsonAsync<List<CompanyResponse>>("/api/companies");

        Assert.Empty(companies!);
    }

    [Fact]
    public async Task Post_MalformedJson_Returns400()
    {
        var content = new StringContent("{ \"name\": \"Acme\",", Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/companies", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_NoCompanies_Returns200WithEmptyList()
    {
        var response = await _client.GetAsync("/api/companies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty((await response.Content.ReadFromJsonAsync<List<CompanyResponse>>())!);
    }

    [Fact]
    public async Task GetAll_WithSearch_ReturnsMatchesOrderedByRelevance()
    {
        await PostCompanyAsync("Acme Solutions", "https://acmesolutions.com");
        await PostCompanyAsync("Contoso", "https://www.contoso.com");
        await PostCompanyAsync("Acme", "https://www.acme.com");

        var companies = await _client.GetFromJsonAsync<List<CompanyResponse>>("/api/companies?search=acme");

        Assert.Equal(["Acme", "Acme Solutions"], companies!.Select(c => c.Name));
    }

    [Fact]
    public async Task GetById_CreatedCompany_Returns200FromLocation()
    {
        var created = await PostCompanyAsync("Acme", "https://www.acme.com");

        var response = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var company = await response.Content.ReadFromJsonAsync<CompanyResponse>();
        Assert.Equal(new CompanyResponse(1, "Acme", "https://www.acme.com"), company);
    }

    [Fact]
    public async Task GetById_UnknownId_Returns404ProblemDetails()
    {
        var response = await _client.GetAsync("/api/companies/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Company with id 999 was not found.", problem!.Detail);
    }

    [Fact]
    public async Task GetById_NonIntegerId_Returns400()
    {
        var response = await _client.GetAsync("/api/companies/abc");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("id"));
    }

    [Fact]
    public async Task UnknownRoute_Returns404ProblemDetails()
    {
        var response = await _client.GetAsync("/api/unknown");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private Task<HttpResponseMessage> PostCompanyAsync(string? name, string? websiteUrl) =>
        _client.PostAsJsonAsync("/api/companies", new { name, websiteUrl });
}
