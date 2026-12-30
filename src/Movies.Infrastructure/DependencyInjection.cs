using Microsoft.Extensions.DependencyInjection;
using Movies.Application.Abstractions.Persistence;
using Movies.Infrastructure.Persistence.Repositories;
using Npgsql;

namespace Movies.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddSingleton(_ =>
            NpgsqlDataSource.Create(connectionString));

        services.AddScoped<IMovieRepository, MovieRepository>();

        return services;
    }
}