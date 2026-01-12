using MoviesApi.Models;

namespace MoviesApi.Repositories
{
    public interface IUserRepository
    {
        Task<bool> CreateAsync(User user, CancellationToken token = default);
        Task<User?> GetByIdAsync(Guid id, CancellationToken token = default);
        Task<User?> GetByUserNameAsync(string userName, CancellationToken token = default);
    }
}
