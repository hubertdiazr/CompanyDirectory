using CompanyDirectory.Api.Dtos;
using CompanyDirectory.Api.Models;
using CompanyDirectory.Api.Repositories;

namespace CompanyDirectory.Api.Services;

public class CompanyService : ICompanyService
{
    // Relevance levels for search: lower is more relevant. NoMatch excludes the company.
    private const int ExactName = 1;
    private const int NameStartsWith = 2;
    private const int NameContains = 3;
    private const int DomainContains = 4;
    private const int NoMatch = 0;

    private readonly ICompanyRepository _repository;
    private readonly ILogger<CompanyService> _logger;

    public CompanyService(ICompanyRepository repository, ILogger<CompanyService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<CreateCompanyResult> CreateAsync(CreateCompanyRequest request)
    {
        if (!DomainMatcher.IsRelevant(request.Name, request.WebsiteUrl))
        {
            var domain = DomainMatcher.GetHost(request.WebsiteUrl) ?? request.WebsiteUrl;
            _logger.LogWarning("Relevance check failed for {Name} and {Domain}", request.Name, domain);
            return new CreateCompanyResult(null, $"The company name '{request.Name}' does not match the website domain '{domain}'.");
        }

        var stored = await _repository.AddAsync(new Company(0, request.Name, request.WebsiteUrl));
        _logger.LogInformation("Company {Id} created: {Name}", stored.Id, stored.Name);
        return new CreateCompanyResult(ToResponse(stored), null);
    }

    public async Task<CompanyResponse?> GetByIdAsync(int id)
    {
        var company = await _repository.GetByIdAsync(id);
        return company is null ? null : ToResponse(company);
    }

    public async Task<IReadOnlyList<CompanyResponse>> GetCompaniesAsync(string? search)
    {
        var companies = await _repository.GetAllAsync();

        if (string.IsNullOrWhiteSpace(search))
        {
            return companies
                .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .Select(ToResponse)
                .ToList();
        }

        var nameTerm = search.Trim();
        var domainTerm = DomainMatcher.NormalizeSearchTerm(search);

        var results = companies
            .Select(c => (Company: c, Level: GetRelevanceLevel(c, nameTerm, domainTerm)))
            .Where(match => match.Level != NoMatch)
            .OrderBy(match => match.Level)
            .ThenBy(match => match.Company.Name, StringComparer.OrdinalIgnoreCase)
            .Select(match => ToResponse(match.Company))
            .ToList();

        _logger.LogDebug("Search '{Search}' returned {Count} companies", search, results.Count);
        return results;
    }

    private static int GetRelevanceLevel(Company company, string nameTerm, string domainTerm)
    {
        if (company.Name.Equals(nameTerm, StringComparison.OrdinalIgnoreCase))
        {
            return ExactName;
        }

        if (company.Name.StartsWith(nameTerm, StringComparison.OrdinalIgnoreCase))
        {
            return NameStartsWith;
        }

        if (company.Name.Contains(nameTerm, StringComparison.OrdinalIgnoreCase))
        {
            return NameContains;
        }

        // Host and domainTerm are both lowercase; an empty term (e.g. "https://") must not match everything.
        var host = DomainMatcher.GetHost(company.WebsiteUrl);
        if (host is not null && domainTerm.Length > 0 && host.Contains(domainTerm, StringComparison.Ordinal))
        {
            return DomainContains;
        }

        return NoMatch;
    }

    private static CompanyResponse ToResponse(Company company) =>
        new(company.Id, company.Name, company.WebsiteUrl);
}
