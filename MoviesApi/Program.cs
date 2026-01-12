using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MoviesApi;
using MoviesApi.Auth;
using MoviesApi.Database;
using MoviesApi.Mappings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var config = builder.Configuration;

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "myCorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173");
    });
});

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(x =>
{
    x.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
        ValidIssuer = config["Jwt:Issuer"],
        ValidAudience = config["Jwt:Audience"],
        ValidateAudience = true,
        ValidateIssuer = true
    };
});

builder.Services.AddAuthorization(x =>
{
    x.AddPolicy(AuthConstants.AdminPolicyName, p => p.RequireClaim(ClaimTypes.Role,AuthConstants.AdminPolicyClaim));
    x.AddPolicy(AuthConstants.UserPolicyName, p => p.RequireAssertion(c => 
    c.User.HasClaim(m => m is { Type: ClaimTypes.Role, Value: AuthConstants.AdminPolicyClaim}) 
        ||
    c.User.HasClaim(m => m is { Type: ClaimTypes.Role, Value: AuthConstants.UserPolicyClaim})
    ));
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddDatabase(config["Database:ConnectionString"]);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("myCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ValidationMappingMiddleware>();
app.MapControllers();

var dpIntializer = app.Services.GetRequiredService<DbInitializer>();
await dpIntializer.InitializeAsync();

app.Run();
