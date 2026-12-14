using System.ComponentModel.DataAnnotations;
using CompanyDirectory.Api.Validation;

namespace CompanyDirectory.Api.Dtos;

/// <summary>
/// Body of POST /api/companies. Values are trimmed on assignment, so validation and storage see clean input.
/// </summary>
public record CreateCompanyRequest
{
    private readonly string _name = "";
    private readonly string _websiteUrl = "";

    [Required(ErrorMessage = "Company name is required.")]
    [MinLength(3, ErrorMessage = "Company name must be at least 3 characters long.")]
    public string Name
    {
        get => _name;
        init => _name = value?.Trim() ?? "";
    }

    [Required(ErrorMessage = "Website URL is required.")]
    [HttpUrl]
    public string WebsiteUrl
    {
        get => _websiteUrl;
        init => _websiteUrl = value?.Trim() ?? "";
    }
}
