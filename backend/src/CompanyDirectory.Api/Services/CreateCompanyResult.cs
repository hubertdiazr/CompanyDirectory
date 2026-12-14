using CompanyDirectory.Api.Dtos;

namespace CompanyDirectory.Api.Services;

/// <summary>
/// Outcome of creating a company: either the created company or a business-rule error, never both.
/// </summary>
public record CreateCompanyResult(CompanyResponse? Company, string? Error);
