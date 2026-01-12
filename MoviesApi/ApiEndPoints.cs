namespace MoviesApi
{
    public  static class ApiEndPoints
    {
        private const string ApiBase = "api";
        public static class Movies
        {
            private const string Base = $"{ApiBase}/movies";
            public const string Create = $"{Base}";
            public const string Get = $"{Base}/{{idOrSlug}}";
            public const string GetAll = $"{Base}";
            public const string Put = $"{Base}/{{id:Guid}}";
            public const string Delete = $"{Base}/{{id:Guid}}";
            public const string Rate = $"{Base}/{{movieId:Guid}}/ratings";
            public const string DeleteRating = $"{Base}/{{movieId:Guid}}/ratings";
        }
        public static class Rating
        {
            public const string Get = $"{ApiBase}/ratings/me";
        }
    }
}
