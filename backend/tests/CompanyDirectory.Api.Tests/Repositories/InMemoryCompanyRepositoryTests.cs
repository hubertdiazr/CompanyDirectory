using CompanyDirectory.Api.Models;
using CompanyDirectory.Api.Repositories;

namespace CompanyDirectory.Api.Tests.Repositories;

public class InMemoryCompanyRepositoryTests
{
    // xUnit creates a new instance of this class per test, so every test starts with an empty repository.
    private readonly InMemoryCompanyRepository _repository = new();

    [Fact]
    public async Task AddAsync_AssignsSequentialIdsStartingAtOne_IgnoringIncomingId()
    {
        var first = await _repository.AddAsync(new Company(99, "Acme", "https://acme.com"));
        var second = await _repository.AddAsync(new Company(0, "Globant", "https://www.globant.com"));

        Assert.Equal(new Company(1, "Acme", "https://acme.com"), first);
        Assert.Equal(new Company(2, "Globant", "https://www.globant.com"), second);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsCompany()
    {
        var added = await _repository.AddAsync(new Company(0, "Acme", "https://acme.com"));

        var found = await _repository.GetByIdAsync(added.Id);

        Assert.Equal(added, found);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        await _repository.AddAsync(new Company(0, "Acme", "https://acme.com"));

        var found = await _repository.GetByIdAsync(42);

        Assert.Null(found);
    }

    [Fact]
    public async Task GetAllAsync_EmptyRepository_ReturnsEmptyList()
    {
        var all = await _repository.GetAllAsync();

        Assert.Empty(all);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCompaniesInInsertionOrder()
    {
        await _repository.AddAsync(new Company(0, "Acme", "https://acme.com"));
        await _repository.AddAsync(new Company(0, "Globant", "https://www.globant.com"));

        var all = await _repository.GetAllAsync();

        Assert.Equal(["Acme", "Globant"], all.Select(c => c.Name));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsSnapshot_NotAffectedByLaterAdds()
    {
        await _repository.AddAsync(new Company(0, "Acme", "https://acme.com"));
        var snapshot = await _repository.GetAllAsync();

        await _repository.AddAsync(new Company(0, "Globant", "https://www.globant.com"));

        Assert.Single(snapshot);
    }

    [Fact]
    public async Task AddAsync_ConcurrentCalls_AssignUniqueIdsWithoutLosingCompanies()
    {
        const int count = 1000;

        // Task.Run puts each AddAsync on a thread-pool thread, so the calls really run in parallel.
        var tasks = Enumerable.Range(1, count)
            .Select(i => Task.Run(() => _repository.AddAsync(new Company(0, $"Company {i}", $"https://company{i}.com"))));
        var added = await Task.WhenAll(tasks);

        Assert.Equal(Enumerable.Range(1, count), added.Select(c => c.Id).Order());
        Assert.Equal(count, (await _repository.GetAllAsync()).Count);
    }
}
