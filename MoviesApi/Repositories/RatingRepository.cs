using Dapper;
using MoviesApi.Database;
using MoviesApi.Models;

namespace MoviesApi.Repositories
{
    public class RatingRepository : IRatingRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public RatingRepository(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }


        public async Task<float?> GetRatingAsync(Guid movieId, CancellationToken token = default)
        {
            using var connection = await _dbConnectionFactory.CreateConnectionAsync();
            return await connection.QuerySingleOrDefaultAsync<float?>(new CommandDefinition("""
                select round(avg(rating),1) from ratings as r
                where movieId = @movieId
                """,new { movieId},cancellationToken: token));
            
        }

        public  async Task<(float? Rating, int? UserRating)> GetRatingAsync(Guid movieId, Guid userId, 
            CancellationToken token = default)
        {
            using var connection = await _dbConnectionFactory.CreateConnectionAsync();
            return await connection.QuerySingleOrDefaultAsync<(float?, int?)>(new CommandDefinition("""
                select round(avg(rating),1), (select  top 1 rating 
                from ratings where movieId = @movieId and userId = @userId)
                from ratings
                """,new {movieId, userId}));
        }

        public async Task<bool> RateMovieAsync(Guid movieId, Guid userId, int rating , 
            CancellationToken token = default)
        {
            using var connection = await _dbConnectionFactory.CreateConnectionAsync();
            var transaction = connection.BeginTransaction();
            var result = await connection.ExecuteAsync(new CommandDefinition("""
                MERGE INTO ratings AS target
                USING (VALUES (@userId, @movieId, @rating)) AS source(userId, movieId, rating)
                ON target.movieId = source.movieId and source.userId = target.userId 
                WHEN MATCHED THEN
                    UPDATE SET rating = @rating
                WHEN NOT MATCHED THEN
                    INSERT (userId, movieId, rating) VALUES (@userId, @movieId, @rating);
                """, new { userId, movieId, rating }, transaction, cancellationToken : token));
            transaction.Commit();
            return result > 0;
        }
        public async Task<bool> DeleteRatingAsync(Guid movieId, Guid userId, CancellationToken token = default)
        {
            using var connection = await _dbConnectionFactory.CreateConnectionAsync();
            var result  = await connection.ExecuteAsync(new CommandDefinition("""
                delete from ratings where movieId = @movieId and 
                userId = @userId
                """,new {movieId,userId}, cancellationToken: token));
            return result > 0;
        }

        public async Task<IEnumerable<MovieRating>> GetRatingsForUserAsync(Guid userId, CancellationToken token = default)
        {
            using var connection = await _dbConnectionFactory.CreateConnectionAsync();
            return await connection.QueryAsync<MovieRating>(new CommandDefinition("""
                select movieId, slug,  r.rating
                from ratings as r
                inner join movies as m on m.Id = r.movieId
                where userId = @userId
                """,new {userId}, cancellationToken: token));
        }
    }
}
