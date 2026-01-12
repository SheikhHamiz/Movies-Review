using FluentValidation;
using MoviesApi.Models;
using MoviesApi.Repositories;
using MoviesApi.Validators;

namespace MoviesApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly UserValidator _userValidator;

        public UserService(IUserRepository repository, UserValidator userValidator)
        {
            _repository = repository;
            _userValidator = userValidator;
        }

        public async Task<bool> CreateAsync(User user, CancellationToken token = default)
        {
            await _userValidator.ValidateAndThrowAsync(user, cancellationToken: token);
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            return await _repository.CreateAsync(user, token);
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken token = default)
        {
            return _repository.GetByIdAsync(id, token);
        }

        public Task<User?> GetByUserNameAsync(string userName, CancellationToken token = default)
        {
            return _repository.GetByUserNameAsync(userName, token);
        }
    }
}
