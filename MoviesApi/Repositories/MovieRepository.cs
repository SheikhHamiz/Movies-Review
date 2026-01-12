using Dapper;
using MoviesApi.Database;
using MoviesApi.Models;

namespace MoviesApi.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MovieRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<bool> CreateAsync(Movie movie, CancellationToken token = default)
        {
           using var connection =  await  _connectionFactory.CreateConnectionAsync();
           var transaction =  connection.BeginTransaction();
            var result = await connection.ExecuteAsync(new CommandDefinition("""
             insert into movies(id, slug, title, yearOfRelease)
             values(@Id, @Slug, @Title, @YearOfRelease)
             """, movie, transaction, cancellationToken: token));
            if (result > 0) 
            {
                foreach (var genre in movie.Genres)
                {
                    await connection.ExecuteAsync(new CommandDefinition("""
                    insert into genres(movieId, name)
                    values(@MovieId, @Name)
                    """, new {MovieId = movie.Id, name = genre}, transaction, cancellationToken: token));
                }
            }
            transaction.Commit();
            return result > 0;
        }
        public async Task<Movie?> GetByIdAsync(Guid id, Guid? userId =default,
            CancellationToken token = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var movie = await connection.QuerySingleOrDefaultAsync<Movie>(new CommandDefinition("""
                select m.*, round(avg(r.rating), 1) as rating, myr.rating as userrating
                from movies as m
                left join ratings as r on r.movieid = m.id
                left join ratings as myr on myr.userid = @userId
                where id = @id
                group by id, myr.rating , m.slug, m.title, m.yearOfRelease
                """
                , new { userId, id },cancellationToken:token));

            if(movie is null)
            {
                return null;
            }
            var genres = await connection.QueryAsync<string>(new CommandDefinition("""
                select name from genres where movieId = @id
                """, new { id }, cancellationToken: token));
            foreach(var genre in genres)
            {
                movie.Genres.Add(genre);
            }
            return movie;
        }

        public async Task<Movie?> GetBySlugAsync(string slug, Guid? userId = default,
            CancellationToken token = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var movie = await connection.QuerySingleOrDefaultAsync<Movie>(new CommandDefinition("""
                select m.*, round(avg(r.rating), 1) as rating, myr.rating as userrating
                from movies as m
                left join ratings as r on r.movieid = m.id
                left join ratings as myr on myr.userid = @userId
                where slug = @slug
                group by id, myr.rating , m.slug, m.title, m.yearOfRelease
                """
                , new { userId, slug }, cancellationToken: token));

            if (movie is null)
            {
                return null;
            }
            var genres = await connection.QueryAsync<string>(new CommandDefinition("""
                select name from genres where movieId = @id
                """, new { id = movie.Id }, cancellationToken: token));
            foreach (var genre in genres)
            {
                movie.Genres.Add(genre);
            }
            return movie;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync(GetAllMovieOptions options,
            CancellationToken token = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var orderClause = string.Empty;
            if (options.SortField is not null) {
                orderClause = $"""
                    order by
                    m.{options.SortField} {(options.SortOrder == SortOrder.ascending ? "asc" : "desc")}
                    """;
            } else
            {
                orderClause = "order by m.id";
            }
            var results = await connection.QueryAsync(new CommandDefinition($"""
                select m.*, STRING_AGG(g.name,',') as genres,
                ROUND(avg(r.rating),1) as rating, myr.rating as userRating
                from MOVIES as m 
                left join GENRES as g on m.id = g.movieId
                left join ratings as r on r.movieid = m.id
                left join ratings as myr on myr.userid = @userId
                where (@title is null or m.title like ('%' + @title + '%'))
                and 
                (@yearOfRelease is null or yearOfRelease = @yearOfRelease)
                group by id, myr.rating, slug, title, yearOfRelease
                {orderClause}
                offset @pageOffset rows
                fetch next @pageSize rows only
                """,new {
                userId = options.UserId,
                title = options.Title,
                yearOfRelease = options.YearOfRelease,
                pageSize = options.PageSize,
                pageOffset = (options.Page - 1) * options.PageSize,
                } 
                ,cancellationToken:token));

            return results.Select(m => new Movie
            {
                Id = m.id,
                Title = m.title,
                YearOfRelease = m.yearOfRelease,
                Rating = (float?)m.rating,
                UserRating = (int?)m.userRating,
                Genres = Enumerable.ToList(m.genres.Split(',')),
            });
        }


        public async Task<bool> UpdateAsync(Movie movie, CancellationToken token = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var transaction = connection.BeginTransaction();
            await connection.ExecuteAsync(new CommandDefinition("""
                delete from genres where movieId = @id
                """, new { id = movie.Id }, transaction, cancellationToken: token));
            foreach (var genre in movie.Genres)
            {
                await connection.ExecuteAsync(new CommandDefinition("""
                    insert into genres(movieId, name)
                    values(@MovieId, @Name)
                    """, new { MovieId = movie.Id, name = genre }, transaction, cancellationToken: token));
            }
            var result = await connection.ExecuteAsync(new CommandDefinition("""
                update movies set slug = @Slug, title = @Title,
                yearOfRelease = @YearOfRelease
                where id = @Id
                """, movie, transaction, cancellationToken: token));

            transaction.Commit();
            return result > 0;
        }
        public async Task<bool> DeleteByIdAsync(Guid id, CancellationToken token = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var transaction = connection.BeginTransaction();
            await connection.ExecuteAsync(new CommandDefinition("""
                delete from genres where movieId = @id
                """, new { id }, transaction, cancellationToken: token));
            var result = await connection.ExecuteAsync(new CommandDefinition("""
                delete from movies where id = @id
                """, new { id }, transaction, cancellationToken: token));
            transaction.Commit();
            return result > 0;
        }

        public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken token = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<bool>(new CommandDefinition("""
                select count(1) from movies where id =@id
                """, new { id }, cancellationToken: token));
        }

        public async Task<int> GetCountAsync(string? title, int? yearOfRelease, 
            CancellationToken token = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            var result = await connection.QuerySingleAsync<int>(new CommandDefinition("""
                select count(*) from movies 
                where (@title is null or title = '%' + @title + '%')
                and ( @yearOfRelease is null or yearOfRelease = @yearOfRelease)
                """,new {title, yearOfRelease}, cancellationToken: token));
            return result;
        }
    }
}
