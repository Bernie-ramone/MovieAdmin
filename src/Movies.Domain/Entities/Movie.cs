namespace Movies.Domain.Entities;

public sealed class Movie
{
    public int Id { get; init; }
    public short ImdbRank { get; init; }
    public required string Title { get; init; }
    public short ReleaseYear { get; init; }
}