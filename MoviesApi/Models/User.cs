namespace MoviesApi.Models
{
    public class User
    {
        public  required Guid Id { get; init; }
        public  required string UserName { get; init; }
        public required string Password { get; set; }
        public required string Role { get; init; }
    }
}
