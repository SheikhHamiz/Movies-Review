namespace MoviesApi.Responses
{
    public class MoviesResponse : PagedResponse<MoviesResponse>
    {
        public IEnumerable<MovieResponse> items { get; init;} = Enumerable.Empty<MovieResponse>();
    }
}
