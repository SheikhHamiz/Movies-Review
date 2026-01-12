namespace MoviesApi.Requests
{
    public class GetAllMovieOptionsRequest : PageRequest
    {
        public required string? Title { get; init; }
        public required int? YearOfRelease { get; init; }
        public required string? SortBy { get; init; }
    }
}
