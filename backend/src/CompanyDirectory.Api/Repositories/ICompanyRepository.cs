using CompanyDirectory.Api.Models;

namespace CompanyDirectory.Api.Repositories;

/// <summary>
/// Data access for companies. Kept minimal so the in-memory storage can be replaced by a database.
/// </summary>
public interface ICompanyRepository
{
    /// <summary>
    /// Stores the company and returns it with its assigned id. The incoming <see cref="Company.Id"/> is ignored.
    /// </summary>
    Task<Company> AddAsync(Company company);

    /// <summary>
    /// Returns the company with the given id, or <c>null</c> if it does not exist.
    /// </summary>
    Task<Company?> GetByIdAsync(int id);

    /// <summary>
    /// Returns a snapshot of all companies, in insertion order.
    /// </summary>
    Task<IReadOnlyList<Company>> GetAllAsync();
}
