using CompanyDirectory.Api.Repositories;
using CompanyDirectory.Api.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

const string AngularDevClientPolicy = "AngularDevClient";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Validation error keys use the JSON property names (camelCase, e.g. "websiteUrl"), like the rest of the API.
builder.Services.AddControllers(options =>
    options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()));

// Error responses use the standard ProblemDetails format (RFC 9457).
builder.Services.AddProblemDetails();

// Singleton: the in-memory data must live for the whole application, shared by all requests.
builder.Services.AddSingleton<ICompanyRepository, InMemoryCompanyRepository>();

// Scoped: the service holds no state of its own, so one instance per request is enough.
builder.Services.AddScoped<ICompanyService, CompanyService>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
        options.AddPolicy(AngularDevClientPolicy, policy =>
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyMethod()
                  .AllowAnyHeader()));
}

var app = builder.Build();

// Configure the HTTP request pipeline.

// Unhandled exceptions → 500 ProblemDetails; error responses without a body (e.g. unknown route) → ProblemDetails.
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseCors(AngularDevClientPolicy);
}

app.UseAuthorization();

app.MapControllers();

app.Run();

// Makes the compiler-generated Program class public so WebApplicationFactory<Program> can use it from the test project.
public partial class Program { }
