using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Auth;
using MoviesApi.Mappings;
using MoviesApi.Requests;
using MoviesApi.Services;

namespace MoviesApi.Controllers
{
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MovieController(IMovieService movieRepository) 
        {
            _movieService = movieRepository;
        }

        [Authorize(AuthConstants.UserPolicyName)]
        [HttpPost(ApiEndPoints.Movies.Create)]
        public async Task<IActionResult> Create([FromBody] CreateMovieRequest request, 
            CancellationToken token)
        {
            var movie = request.MapToMovie();

            await _movieService.CreateAsync(movie, token);
            var response = movie.MapToResponse();
            return CreatedAtAction(nameof(Get),new { idOrSlug =  response.Id}, response);
        }
        [HttpGet(ApiEndPoints.Movies.Get)]
        public async Task<IActionResult> Get([FromRoute] string  idOrSlug, 
            CancellationToken token)
        {
            var userId = HttpContext.GetUserId();
            
            var movie = Guid.TryParse(idOrSlug, out var id)
                ? await _movieService.GetByIdAsync(id, userId, token)
                : await _movieService.GetBySlugAsync(idOrSlug, userId, token);

            if (movie is null)
            {
                return NotFound();
            }
            var response = movie.MapToResponse();
            return Ok(response);
        }

        [HttpGet(ApiEndPoints.Movies.GetAll)]
        public async Task<IActionResult> GetAllMovies([FromQuery] GetAllMovieOptionsRequest request,
            CancellationToken token)
        {
            var userId = HttpContext.GetUserId();
            var options = request.MapToGetAllMovieOptions().WithUser(userId);

            var movies =  await _movieService.GetAllAsync(options, token);
            var movieCount = await _movieService.GetCountAsync(options.Title,
                options.YearOfRelease, token);

            var response = movies.MapToResponse(request.Page, request.PageSize, movieCount);
            return Ok(response);
        }
        [Authorize(AuthConstants.UserPolicyName)]
        [HttpPut(ApiEndPoints.Movies.Put)]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateMovieRequest request,
            CancellationToken token)
        {
            var userId = HttpContext.GetUserId();

            var movie = request.MapToMovie(id);
            var updatedMovie = await _movieService.UpdateAsync(movie, userId, token);
            if(updatedMovie is null)
            {
                return NotFound();
            }
            var response = movie.MapToResponse();
            return Ok(response);
        }
        [Authorize(AuthConstants.AdminPolicyName)]
        [HttpDelete(ApiEndPoints.Movies.Delete)]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken token)
        {
            var deleted = await _movieService.DeleteByIdAsync(id, token);
            if(!deleted)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
