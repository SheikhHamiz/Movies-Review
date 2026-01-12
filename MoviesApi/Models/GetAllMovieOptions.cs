namespace MoviesApi.Models
{
    public class GetAllMovieOptions
    {
        public Guid? UserId { get; set; }
        public required string? Title { get; set; }
        public required int? YearOfRelease { get; set; }
        public required string? SortField { get; set; }
        public required SortOrder? SortOrder { get; set; }
        public required int Page { get; set; }
        public required int PageSize { get; set; }

    }
    public enum SortOrder
    {
        unSorted,
        ascending,
        descending,
    }
}
