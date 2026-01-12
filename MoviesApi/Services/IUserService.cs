using MoviesApi.Models;

namespace MoviesApi.Services
{
    public interface IUserService
    {
        Task<bool> CreateAsync(User user, CancellationToken token = default);
        Task<User?> GetByIdAsync(Guid id, CancellationToken token = default);
        Task<User?> GetByUserNameAsync(string userName, CancellationToken token = default);
    }
}
