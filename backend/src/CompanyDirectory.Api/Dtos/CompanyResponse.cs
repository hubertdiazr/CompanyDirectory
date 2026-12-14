namespace CompanyDirectory.Api.Dtos;

/// <summary>
/// Company as returned by the API.
/// </summary>
public record CompanyResponse(int Id, string Name, string WebsiteUrl);
