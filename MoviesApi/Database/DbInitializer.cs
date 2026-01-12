using Dapper;

namespace MoviesApi.Database
{
    public class DbInitializer
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DbInitializer(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task InitializeAsync()
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync("""
             IF NOT EXISTS (
                    SELECT * 
                    FROM SYS.TABLES 
                    WHERE TABLES.NAME = 'MOVIES'
             )
             BEGIN
             CREATE TABLE MOVIES (
                id UNIQUEIDENTIFIER primary key,
                slug varchar(255) not null,
                title varchar(255) not null,
                yearOfRelease integer not null
             );
             END;
             """);
            await connection.ExecuteAsync("""
                IF NOT EXISTS (
                    SELECT * 
                    FROM sys.indexes 
                    WHERE name = 'movies_slug_idx' 
                    AND object_id = OBJECT_ID('movies')
                )
                BEGIN
                    CREATE UNIQUE INDEX movies_slug_idx
                    ON movies (slug);
                END;
                """);
            await connection.ExecuteAsync("""
             IF NOT EXISTS (
                    SELECT * 
                    FROM SYS.TABLES 
                    WHERE TABLES.NAME = 'GENRES'
             )
             BEGIN
             CREATE TABLE GENRES (
                movieId UNIQUEIDENTIFIER references movies(id),
                name varchar(255) not null
             );
             END;
             """);
            await connection.ExecuteAsync("""
                IF NOT EXISTS (
                    SELECT * 
                    FROM SYS.TABLES
                    WHERE TABLES.NAME = 'USERS'
                )
                BEGIN
                CREATE TABLE USERS (
                    ID UNIQUEIDENTIFIER PRIMARY KEY,
                    USERNAME VARCHAR(255) NOT NULL,
                    PASSWORD VARCHAR(255) NOT NULL,
                    ROLE VARCHAR(255) NOT NULL
                );
                END;
                """);
            await connection.ExecuteAsync("""
                IF NOT EXISTS (
                    SELECT * 
                    FROM sys.indexes 
                    WHERE name = 'user_name_idx' 
                    AND object_id = OBJECT_ID('users')
                )
                BEGIN
                    CREATE UNIQUE INDEX user_name_idx
                    ON users (username);
                END;
                """);
            await connection.ExecuteAsync("""
                IF NOT EXISTS (
                    SELECT * 
                    FROM SYS.TABLES
                    WHERE TABLES.NAME = 'Ratings'
                )
                BEGIN
                CREATE TABLE Ratings (
                    UserId UNIQUEIDENTIFIER references Users(Id),
                    movieId UNIQUEIDENTIFIER references Movies(Id),
                    rating integer not null,
                    primary key (userId, movieId)
                );
                END;
                """);
        }
    }
}
