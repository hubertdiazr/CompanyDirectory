namespace CompanyDirectory.Api.Models;

/// <summary>
/// Internal company entity. Never exposed by the API; responses use DTOs instead.
/// </summary>
public record Company(int Id, string Name, string WebsiteUrl);
