using CompanyDirectory.Api.Dtos;

namespace CompanyDirectory.Api.Services;

/// <summary>
/// Business rules for companies: relevance validation on creation and relevance-ordered search.
/// </summary>
public interface ICompanyService
{
    /// <summary>
    /// Creates the company if its name is relevant to its website domain; otherwise returns an error.
    /// </summary>
    Task<CreateCompanyResult> CreateAsync(CreateCompanyRequest request);

    /// <summary>
    /// Returns the company with the given id, or <c>null</c> if it does not exist.
    /// </summary>
    Task<CompanyResponse?> GetByIdAsync(int id);

    /// <summary>
    /// Without a search term, returns all companies alphabetically; with one, returns the matches ordered by relevance.
    /// </summary>
    Task<IReadOnlyList<CompanyResponse>> GetCompaniesAsync(string? search);
}
