using CompanyDirectory.Api.Dtos;
using CompanyDirectory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyDirectory.Api.Controllers;

/// <summary>
/// HTTP layer only: translates service results into status codes. Business rules live in <see cref="ICompanyService"/>.
/// </summary>
[ApiController]
[Route("api/companies")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _service;

    public CompaniesController(ICompanyService service)
    {
        _service = service;
    }

    // POST /api/companies
    [HttpPost]
    public async Task<ActionResult<CompanyResponse>> Create(CreateCompanyRequest request)
    {
        var result = await _service.CreateAsync(request);

        if (result.Error is not null)
        {
            // Same 400 shape as the automatic format validation, with the error under "websiteUrl".
            ModelState.AddModelError("websiteUrl", result.Error);
            return ValidationProblem(ModelState);
        }

        var company = result.Company!;
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    // GET /api/companies?search=acme
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CompanyResponse>>> GetAll([FromQuery] string? search)
    {
        var companies = await _service.GetCompaniesAsync(search);
        return Ok(companies);
    }

    // GET /api/companies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyResponse>> GetById(int id)
    {
        var company = await _service.GetByIdAsync(id);

        if (company is null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Company with id {id} was not found.");
        }

        return company;
    }
}
