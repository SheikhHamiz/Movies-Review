using System.Text.RegularExpressions;

namespace MoviesApi.Models
{
    public  partial class Movie
    {
        public Guid Id { get; init; }
        public required string Title { get; set; }
        public required int YearOfRelease { get; set; }
        public string Slug => GenerateSlug();
        public float? Rating { get; set; }
        public int? UserRating { get; set; }

        public List<string> Genres { get; set; } = new();
        private string GenerateSlug()
        {
            var sluggedTitle = SlugRegex().Replace(Title, String.Empty).ToLower().Replace(" ", "-");
            return $"{sluggedTitle}-{YearOfRelease}";
        }
        [GeneratedRegex("[^A-Za-z0-9 _ -]", RegexOptions.NonBacktracking, 5)]
        private static partial Regex SlugRegex();
    }
}
