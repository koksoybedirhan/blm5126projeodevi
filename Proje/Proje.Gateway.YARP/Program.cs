using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Proje.Gateway.YARP.Context;
using Proje.Gateway.YARP.Dtos;
using Proje.Gateway.YARP.Models;
using Proje.Gateway.YARP.Services;
using System.Text;
using TS.Result;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.TokenValidationParameters = new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration.GetSection("JWT:Issuer").Value,
        ValidAudience = builder.Configuration.GetSection("JWT:Audience").Value,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("JWT:SecretKey").Value ?? "")),
        ValidateLifetime = true
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors(x =>
    x.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.MapGet("/", () => "Hello World!");

app.MapPost("/auth/register", async (RegisterDto request, ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    bool isUserNameExists = await context.Users.AnyAsync(p => p.UserName == request.UserName, cancellationToken);

    if (isUserNameExists)
    {
        return Results.BadRequest(Result<string>.Failure("The username has already been taken."));
    }

    User user = new()
    {
        UserName = request.UserName,
        Password = request.Password
    };

    await context.AddAsync(user, cancellationToken);
    await context.SaveChangesAsync(cancellationToken);

    return Results.Ok(Result<string>.Succeed("User registration was successful."));
});

app.MapPost("/auth/login", async (LoginDto request, ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    User? user = await context.Users.FirstOrDefaultAsync(p => p.UserName == request.UserName, cancellationToken);

    if (user is null)
    {
        return Results.BadRequest(Result<string>.Failure("User not found."));
    }

    JwtProvider jwtProvider = new(builder.Configuration);
    string token = jwtProvider.CreateToken(user);
    return Results.Ok(Result<string>.Succeed(token));
});

app.UseAuthentication();
app.UseAuthorization();

app.MapReverseProxy();

using (var scope = app.Services.CreateScope())
{
    var srv = scope.ServiceProvider;
    var context = srv.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}

app.Run();
