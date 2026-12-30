using Dapper;
using Movies.Application.Abstractions.Persistence;
using Movies.Domain.Entities;
using Npgsql;

namespace Movies.Infrastructure.Persistence.Repositories;

public sealed class MovieRepository(NpgsqlDataSource dataSource) : IMovieRepository
{
    public async Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                id AS "Id",
                imdb_rank AS "ImdbRank",
                title AS "Title",
                release_year AS "ReleaseYear"
            FROM public.movies
            WHERE id = @Id;
            """;

        await using var connection =
            await dataSource.OpenConnectionAsync(cancellationToken);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new { Id = id },
            cancellationToken: cancellationToken);

        return await connection
            .QuerySingleOrDefaultAsync<Movie>(command);
    }
}
