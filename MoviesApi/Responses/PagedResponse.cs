namespace MoviesApi.Responses
{
    public class PagedResponse<TResponse>
    {
        public IEnumerable<TResponse> items { get; init; } = Enumerable.Empty<TResponse>();
        public int PageSize { get; init; }
        public int Page {  get; init; }
        public int Total { get; init; }
        public bool HasNext  => Total > (Page* PageSize);
    }
}
