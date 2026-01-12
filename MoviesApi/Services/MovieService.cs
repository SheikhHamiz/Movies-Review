using FluentValidation;
using MoviesApi.Models;
using MoviesApi.Repositories;
using MoviesApi.Repository;

namespace MoviesApi.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _repository;
        private readonly IValidator<Movie> _movieValidator;
        private readonly IRatingRepository _ratingRepository;
        private readonly IValidator<GetAllMovieOptions> _optionsValidator;

        public MovieService(IMovieRepository repository,
            IValidator<Movie> movieValidator, IRatingRepository ratingRepository, 
            IValidator<GetAllMovieOptions> optionsValidator)
        {
            _repository = repository;
            _movieValidator = movieValidator;
            _ratingRepository = ratingRepository;
            _optionsValidator = optionsValidator;
        }

        public async Task<bool> CreateAsync(Movie movie, CancellationToken token = default)
        {
            await _movieValidator.ValidateAndThrowAsync(movie, cancellationToken: token); 
            return await _repository.CreateAsync(movie, token);
        }


        public async Task<IEnumerable<Movie>> GetAllAsync(GetAllMovieOptions options, 
            CancellationToken token = default)
        {
            await _optionsValidator.ValidateAndThrowAsync(options, cancellationToken: token);
            return await _repository.GetAllAsync(options, token);
        }

        public Task<Movie?> GetByIdAsync(Guid id, Guid? userId = default, 
            CancellationToken token = default)
        {
            return _repository.GetByIdAsync(id, userId, token);
        }

        public Task<Movie?> GetBySlugAsync(string slug, Guid? userId = default, 
            CancellationToken token = default)
        {
            return _repository.GetBySlugAsync(slug, userId, token);
        }

        public async Task<Movie?> UpdateAsync(Movie movie, Guid? userId = default, 
            CancellationToken token = default)
        {
            await _movieValidator.ValidateAndThrowAsync(movie, cancellationToken : token);
            var movieExists = await _repository.ExistsByIdAsync(movie.Id, token);
            if (!movieExists)
            {
                return null;
            }
            await _repository.UpdateAsync(movie, token);
            if(!userId.HasValue)
            {
               var rating = await _ratingRepository.GetRatingAsync(movie.Id,token);
                movie.Rating = rating;
            }
            var result = await _ratingRepository.GetRatingAsync(movie.Id, userId.Value, token);
            movie.Rating = result.Rating;
            movie.UserRating = result.UserRating;
            return movie;
        }
        public Task<bool> DeleteByIdAsync(Guid id,CancellationToken token = default)
        {
            return _repository.DeleteByIdAsync(id, token);
        }

        public Task<int> GetCountAsync(string? title, int? yearOfRelease, CancellationToken token = default)
        {
            return _repository.GetCountAsync(title, yearOfRelease, token);
        }
    }
}
