using Movies.Domain.Entities;

namespace Movies.Application.Abstractions.Persistence;

public interface IMovieRepository
{
    Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken);

}
