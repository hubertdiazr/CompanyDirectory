using CompanyDirectory.Api.Models;

namespace CompanyDirectory.Api.Repositories;

/// <summary>
/// Thread-safe in-memory storage. Registered as a singleton, so one lock guards the list and the id counter.
/// </summary>
public class InMemoryCompanyRepository : ICompanyRepository
{
    private readonly List<Company> _companies = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public Task<Company> AddAsync(Company company)
    {
        lock (_lock)
        {
            var stored = company with { Id = _nextId };
            _nextId++;
            _companies.Add(stored);
            return Task.FromResult(stored);
        }
    }

    public Task<Company?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_companies.FirstOrDefault(c => c.Id == id));
        }
    }

    public Task<IReadOnlyList<Company>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<Company>>(_companies.ToList());
        }
    }
}
