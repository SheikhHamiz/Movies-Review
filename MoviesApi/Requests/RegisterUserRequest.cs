namespace MoviesApi.Requests
{
    public class RegisterUserRequest
    {
        public string UserName { get; init; }
        public string Password { get; init; }
        public string Role { get; init; }
    }
}
