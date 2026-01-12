
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentValidation;
using Microsoft.IdentityModel.Tokens;
using MoviesApi.Models;

namespace MoviesApi.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private const string secretKey = "ForTheLoveOfGodStoreAndLoadThisSecurely";
        private static readonly TimeSpan TokenLifeTime = TimeSpan.FromHours(8);
        private readonly IUserService _userService;
        public AuthenticationService(IUserService userService)
        {
            _userService = userService;
        }

        public string GenerateToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Sub,user.UserName),
                new("userid",user.Id.ToString()),
            };
            claims.Add(new Claim(ClaimTypes.Role, user.Role));
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.Add(TokenLifeTime),
                Issuer = "https://localhost:5000",
                Audience = "https://localhost:5000",
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature),
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwt = tokenHandler.WriteToken(token);
            return jwt;
        }

        public async Task<User?> ValidateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                var errors = new FluentValidation.Results.ValidationFailure[2];
                if (string.IsNullOrEmpty(username)) 
                {
                    errors[0] = new FluentValidation.Results.ValidationFailure
                    {
                        PropertyName = "username",
                        ErrorMessage = "enter username"
                    };
                }
                if(string.IsNullOrEmpty(password))
                {
                    errors[1] = new FluentValidation.Results.ValidationFailure
                    {
                        PropertyName = "password",
                        ErrorMessage = "enter password"
                    };
                }
                throw new ValidationException(errors);
            }
            var user = await _userService.GetByUserNameAsync(username);
            if (user is null) 
            {
                throw new ValidationException(new []
                {
                    new FluentValidation.Results.ValidationFailure
                    {
                        PropertyName = "username",
                        ErrorMessage = $"No user with username: {username} exists"
                    }
                });
            }
            if(BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return user;
            }
            return null;
        }
    }
}
