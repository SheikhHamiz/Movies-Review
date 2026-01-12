using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Auth;
using MoviesApi.Mappings;
using MoviesApi.Requests;
using MoviesApi.Services;

namespace MoviesApi.Controllers
{
    [ApiController]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }
        [Authorize]
        [HttpPut(ApiEndPoints.Movies.Rate)]
        public async Task<IActionResult> RateMovie([FromRoute] Guid movieId, 
            [FromBody] RateMovieRequest request, CancellationToken token)
        {
            var userId = HttpContext.GetUserId();
            var result = await _ratingService.RateMovieAsync(movieId, userId!.Value, request.Rating, token);
            return result ? Ok() : NotFound();
        }
        [Authorize]
        [HttpDelete(ApiEndPoints.Movies.DeleteRating)]
        public async Task<IActionResult> DeleteRating([FromRoute] Guid movieId, CancellationToken token)
        {
            var userId = HttpContext.GetUserId();
            var result = await _ratingService.DeleteRatingAsync(movieId, userId!.Value, token);
            return result ? Ok() : NotFound();
        }
        [Authorize]
        [HttpGet(ApiEndPoints.Rating.Get)]
        public async Task<IActionResult> GetUserRating(CancellationToken token)
        {
            var userId = HttpContext.GetUserId();
            var ratings = await _ratingService.GetRatingsForUserAsync(userId!.Value, token);
            var response = ratings.MapToReponse();
            return Ok(response);
        }

    }
}
