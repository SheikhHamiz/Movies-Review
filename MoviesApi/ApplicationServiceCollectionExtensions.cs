using FluentValidation;
using MoviesApi.Database;
using MoviesApi.Repositories;
using MoviesApi.Repository;
using MoviesApi.Services;
using MoviesApi.Validators;

namespace MoviesApi
{
    public  static  class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services) 
        {
            services.AddSingleton<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<IUserRepository, UserRespository>();
            services.AddSingleton<IUserService, UserService>();
            services.AddSingleton<IRatingService, RatingService>();
            services.AddSingleton<IRatingRepository, RatingRepository>();
            services.AddSingleton<IMovieRepository, MovieRepository>();
            services.AddSingleton<IMovieService, MovieService>();
            services.AddValidatorsFromAssemblyContaining<MovieValidator>(ServiceLifetime.Singleton);
            return services;
        }
        public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
        {
            services.AddSingleton<IDbConnectionFactory>(_ 
                => new SqlServerConnection(connectionString));
            services.AddSingleton<DbInitializer>();
            return services;
        }
    }
}
