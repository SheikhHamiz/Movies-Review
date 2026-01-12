using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Mappings;
using MoviesApi.Requests;
using MoviesApi.Services;

namespace MoviesApi.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IUserService _userService;

        public AuthenticationController(IUserService userService, 
            IAuthenticationService authenticationService)
        {
            _userService = userService;
            _authenticationService = authenticationService;
        }

        [HttpPost("register")]
        public  async Task<IActionResult> GenerateToken([FromBody] RegisterUserRequest request)
        {
            var user = request.MapToUser();
            await _userService.CreateAsync(user);
            var jwt = _authenticationService.GenerateToken(user);
            return Ok(jwt);
        }
        [HttpPost("login")]
        public async Task<IActionResult> GenerateToken([FromBody] LoginRequest request)
        {
            var user =  await _authenticationService.ValidateUser(request.Username, request.Password);
            if (user is null)
            {
                throw new ValidationException(new[] {
                    new ValidationFailure
                    {
                        PropertyName =  "password",
                        ErrorMessage = "wrong password entered please try again"

                    }
                });
            }
            var jwt = _authenticationService.GenerateToken(user);
            return Ok(jwt);
        }
    }
}
