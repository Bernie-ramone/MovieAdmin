using Movies.Application.Abstractions.Persistence;

namespace Movies.Application.Features.Movies.GetMovieById;

public sealed class GetMovieByIdQueryHandler(IMovieRepository repository)
{
    public async Task<MovieResponse?> HandleAsync(
        GetMovieByIdQuery query,
        CancellationToken cancellationToken)
    {
        var movie = await repository.GetByIdAsync(
            query.Id,
            cancellationToken);

        if (movie is null)
        {
            return null;
        }

        return new MovieResponse(
            movie.Id,
            movie.ImdbRank,
            movie.Title,
            movie.ReleaseYear);
    }

}
