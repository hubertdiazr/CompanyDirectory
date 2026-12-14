namespace CompanyDirectory.Api.Dtos;

/// <summary>
/// Body of POST /api/companies. Values are trimmed on assignment, so validation and storage see clean input.
/// </summary>
public record CreateCompanyRequest
{
    private readonly string _name = "";
    private readonly string _websiteUrl = "";

    public string Name
    {
        get => _name;
        init => _name = value?.Trim() ?? "";
    }

    public string WebsiteUrl
    {
        get => _websiteUrl;
        init => _websiteUrl = value?.Trim() ?? "";
    }
}
