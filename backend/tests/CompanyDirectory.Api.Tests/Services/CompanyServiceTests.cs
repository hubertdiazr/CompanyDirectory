using CompanyDirectory.Api.Dtos;
using CompanyDirectory.Api.Models;
using CompanyDirectory.Api.Repositories;
using CompanyDirectory.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace CompanyDirectory.Api.Tests.Services;

public class CompanyServiceTests
{
    // Real in-memory repository (no mocks); NullLogger discards log messages.
    private readonly InMemoryCompanyRepository _repository = new();
    private readonly CompanyService _service;

    public CompanyServiceTests()
    {
        _service = new CompanyService(_repository, NullLogger<CompanyService>.Instance);
    }

    [Fact]
    public async Task CreateAsync_RelevantName_StoresTrimmedCompanyAndReturnsIt()
    {
        var request = new CreateCompanyRequest { Name = "  Acme  ", WebsiteUrl = " https://www.acme.com " };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Error);
        Assert.Equal(new CompanyResponse(1, "Acme", "https://www.acme.com"), result.Company);
        Assert.Single(await _repository.GetAllAsync());
    }

    [Fact]
    public async Task CreateAsync_NameNotRelevant_ReturnsErrorAndStoresNothing()
    {
        var request = new CreateCompanyRequest { Name = "Acme", WebsiteUrl = "https://www.example.com" };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Company);
        Assert.Equal("The company name 'Acme' does not match the website domain 'example.com'.", result.Error);
        Assert.Empty(await _repository.GetAllAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsCompany()
    {
        var stored = await _repository.AddAsync(new Company(0, "Acme", "https://acme.com"));

        var found = await _service.GetByIdAsync(stored.Id);

        Assert.Equal(new CompanyResponse(stored.Id, "Acme", "https://acme.com"), found);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        Assert.Null(await _service.GetByIdAsync(42));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetCompaniesAsync_NoSearchTerm_ReturnsAllAlphabetically(string? search)
    {
        await AddCompaniesAsync(("Contoso", "https://contoso.com"), ("acme", "https://acme.com"), ("Bravo", "https://bravo.com"));

        var companies = await _service.GetCompaniesAsync(search);

        Assert.Equal(["acme", "Bravo", "Contoso"], companies.Select(c => c.Name));
    }

    [Fact]
    public async Task GetCompaniesAsync_SearchTerm_OrdersByRelevanceLevel()
    {
        await AddCompaniesAsync(
            ("Global Acme Services", "https://globalacme.com"),
            ("Roadrunner Supplies", "https://acme-partners.com"),
            ("Acme Solutions", "https://acmesolutions.com"),
            ("Contoso", "https://contoso.com"),
            ("Acme", "https://acme.com"));

        var companies = await _service.GetCompaniesAsync("acme");

        // Exact name, name starts with, name contains, domain only; Contoso does not match.
        Assert.Equal(
            ["Acme", "Acme Solutions", "Global Acme Services", "Roadrunner Supplies"],
            companies.Select(c => c.Name));
    }

    [Fact]
    public async Task GetCompaniesAsync_SameRelevanceLevel_OrdersAlphabetically()
    {
        await AddCompaniesAsync(("Acme Zeta", "https://acmezeta.com"), ("Acme Alpha", "https://acmealpha.com"));

        var companies = await _service.GetCompaniesAsync("acme");

        Assert.Equal(["Acme Alpha", "Acme Zeta"], companies.Select(c => c.Name));
    }

    [Theory]
    [InlineData("contoso.com")]
    [InlineData("www.contoso.com")]
    [InlineData("https://www.contoso.com/")]
    public async Task GetCompaniesAsync_DomainSearch_FindsCompanyByWebsite(string search)
    {
        await AddCompaniesAsync(("Contoso Ltd", "https://www.contoso.com"), ("Acme", "https://acme.com"));

        var companies = await _service.GetCompaniesAsync(search);

        Assert.Equal(["Contoso Ltd"], companies.Select(c => c.Name));
    }

    [Theory]
    [InlineData("nothing-matches")]
    [InlineData("https://")]
    public async Task GetCompaniesAsync_NoMatches_ReturnsEmptyList(string search)
    {
        await AddCompaniesAsync(("Acme", "https://acme.com"), ("Contoso", "https://contoso.com"));

        var companies = await _service.GetCompaniesAsync(search);

        Assert.Empty(companies);
    }

    // Seeds through the repository so search tests do not depend on the relevance rule.
    private async Task AddCompaniesAsync(params (string Name, string WebsiteUrl)[] companies)
    {
        foreach (var (name, websiteUrl) in companies)
        {
            await _repository.AddAsync(new Company(0, name, websiteUrl));
        }
    }
}
