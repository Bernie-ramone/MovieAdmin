using Movies.Infrastructure;
using Scalar.AspNetCore;
using Movies.Application.Features.Movies.GetMovieById;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration
    .GetConnectionString("MoviesDb")
    ?? throw new InvalidOperationException("Connection string 'MoviesDb' was not found.");

builder.Services.AddInfrastructure(connectionString);

builder.Services.AddScoped<GetMovieByIdQueryHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
