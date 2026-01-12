using Azure.Core;
using Microsoft.Extensions.Configuration.UserSecrets;
using MoviesApi.Models;
using MoviesApi.Requests;
using MoviesApi.Responses;

namespace MoviesApi.Mappings
{
    public static class ContractMapping
    {
        public static Movie MapToMovie(this CreateMovieRequest request)
        {
            return new Movie
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                YearOfRelease = request.YearOfRelease,
                Genres = request.Genres.ToList(),
            };
        }
        public static Movie MapToMovie(this UpdateMovieRequest request, Guid id)
        {
            return new Movie
            {
                Id = id,
                Title = request.Title,
                YearOfRelease = request.YearOfRelease,
                Genres = request.Genres.ToList(),
            };
        }
        public static MovieResponse MapToResponse(this Movie movie)
        {
            return new MovieResponse
            {
                Id = movie.Id,
                Slug = movie.Slug,
                Title = movie.Title,
                YearOfRelease = movie.YearOfRelease,
                Rating = movie.Rating,
                UserRating = movie.UserRating,
                Genres = movie.Genres.ToList(),
            };
        }
        public static MoviesResponse MapToResponse(this IEnumerable<Movie> movies, 
            int page, int pageSize, int total)
        {
            return new MoviesResponse
            {
                items = movies.Select(MapToResponse),
                Page = page,
                PageSize = pageSize,
                Total = total
            };

        }
        public static User MapToUser(this RegisterUserRequest request)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                UserName = request.UserName,
                Password =  request.Password,
                Role = request.Role,
            };
        }
        public static IEnumerable<MovieRatingResponse> MapToReponse(this IEnumerable<MovieRating> ratings)
        {
            return ratings.Select(x =>
                new MovieRatingResponse
                {
                    MovieId = x.MovieId,
                    Slug = x.Slug,
                    Rating = x.Rating,
                }
            );
        }

        public static GetAllMovieOptions MapToGetAllMovieOptions(this GetAllMovieOptionsRequest options)
        {
            return new GetAllMovieOptions
            {
                Title = options.Title,
                YearOfRelease = options.YearOfRelease,
                SortField = options.SortBy?.Trim('+','-'),
                SortOrder = options.SortBy is null ? SortOrder.unSorted :
                            options.SortBy.StartsWith('-') ? SortOrder.descending:
                            SortOrder.ascending,
                Page = options.Page,
                PageSize = options.PageSize,
            };
        }
        public static GetAllMovieOptions WithUser(this GetAllMovieOptions options, Guid? userId)
        {
            options.UserId = userId;
            return options;
        }
       
    }
}
