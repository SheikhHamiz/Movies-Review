using FluentValidation;
using MoviesApi.Models;
using MoviesApi.Repositories;
using MoviesApi.Services;


namespace MoviesApi.Validators
{
    public class UserValidator : AbstractValidator<User>
    {
        private readonly IUserRepository _userRepository;

        public UserValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.UserName).MinimumLength(6).NotEmpty().MustAsync(NoDuplicateEntry)
                .WithMessage("A user with this username already exists try logging in"); ; 
            RuleFor(x => x.Password).MinimumLength(6).NotEmpty();
            RuleFor(x => x.Role).NotEmpty();
        }

        private async Task<bool> NoDuplicateEntry(User user, string userName, CancellationToken token)
        {
            var existingUser = await _userRepository.GetByUserNameAsync(userName);
            return existingUser is null;
        }
    }
}
