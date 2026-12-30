using Microsoft.AspNetCore.Mvc;
using Movies.Application.Features.Movies;
using Movies.Application.Features.Movies.GetMovieById;

namespace Movies.API.Controllers;

[ApiController]
[Route("api/movies")]
public sealed class MoviesController(
    GetMovieByIdQueryHandler handler) : ControllerBase
{
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(MovieResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var query = new GetMovieByIdQuery(id);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
    
}
