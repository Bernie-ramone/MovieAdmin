
namespace Movies.Application.Features.Movies;

public sealed record MovieResponse(
    int Id,
    short ImdbRank,
    string Title,
    short ReleaseYear);
