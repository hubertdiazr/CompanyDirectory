using CompanyDirectory.Api.Repositories;
using CompanyDirectory.Api.Services;

const string AngularDevClientPolicy = "AngularDevClient";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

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
