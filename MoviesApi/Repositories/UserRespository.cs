using Dapper;
using MoviesApi.Database;
using MoviesApi.Models;

namespace MoviesApi.Repositories
{
    public class UserRespository : IUserRepository
    {
        private readonly IDbConnectionFactory _dbConnection;

        public UserRespository(IDbConnectionFactory dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> CreateAsync(User user, CancellationToken token = default)
        {
            using var connection =  await _dbConnection.CreateConnectionAsync();
            var transaction =  connection.BeginTransaction();
            var result  = await connection.ExecuteAsync(new CommandDefinition("""
                insert into users(id, userName, password, role)
                values(@Id, @UserName, @Password, @Role )
                """,user,transaction, cancellationToken: token));
            transaction.Commit();
            return result > 0;
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken token = default)
        {
            using var connection = await _dbConnection.CreateConnectionAsync();
            var user = await connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition("""
                select * from users where id = @id
                """,new { id}, cancellationToken: token));
            return user is null ? null : user;
        }

        public async Task<User?> GetByUserNameAsync(string userName, CancellationToken token = default)
        {
            using var connection = await _dbConnection.CreateConnectionAsync();
            var user = await connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition("""
                select * from  users where userName = @userName
                """, new { userName }, cancellationToken: token));
            return user is null ? null : user;
        }
    }
}
