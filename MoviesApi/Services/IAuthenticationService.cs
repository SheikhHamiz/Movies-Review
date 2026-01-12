using MoviesApi.Models;

namespace MoviesApi.Services
{
    public interface IAuthenticationService
    {
        Task<User?> ValidateUser(string username, string password);
        string GenerateToken(User user);
    }
}
