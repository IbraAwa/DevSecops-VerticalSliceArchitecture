using Database.Infrastructure;
using DevSecops_VerticalSliceArchitecture.Features.Employees.Create;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

string connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("La chaîne de connexion 'Default' est introuvable.");

builder.Services.AddDatabaseInfrastructure(connectionString);
builder.Services.AddScoped<ICreateEmployeeValidator, CreateEmployeeValidator>();
builder.Services.AddScoped<ICreateEmployeeHandler, CreateEmployeeHandler>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
