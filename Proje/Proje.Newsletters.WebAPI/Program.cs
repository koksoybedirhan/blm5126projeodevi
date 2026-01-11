using Microsoft.EntityFrameworkCore;
using Proje.Newsletters.WebAPI.Context;
using Proje.Newsletters.WebAPI.Dtos;
using Proje.Newsletters.WebAPI.Models;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql"));
});

var app = builder.Build();

app.MapGet("/", () => "Newsletters Service is running.");

static bool IsValidEmail(string email)
{
    if (string.IsNullOrWhiteSpace(email)) return false;
    return Regex.IsMatch(email.Trim(), @"^\S+@\S+\.\S+$");
}

app.MapPost("/subscribe", async (
    SubscribeDto request,
    ApplicationDbContext context,
    CancellationToken cancellationToken) =>
{
    if (!IsValidEmail(request.Email))
        return Results.BadRequest(new Result<string>("Valid email is required."));

    var email = request.Email.Trim().ToLower();

    var existing = await context.Subscribers
        .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    if (existing is null)
    {
        Subscriber subscriber = new()
        {
            Email = email,
            IsSubscribed = true
        };

        await context.Subscribers.AddAsync(subscriber, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Results.Ok(new Result<string>("Subscribed successfully."));
    }

    existing.IsSubscribed = true;
    await context.SaveChangesAsync(cancellationToken);

    return Results.Ok(new Result<string>("Already subscribed."));
});

app.MapPost("/unsubscribe", async (
    UnsubscribeDto request,
    ApplicationDbContext context,
    CancellationToken cancellationToken) =>
{
    var email = request.Email.Trim().ToLower();

    var existing = await context.Subscribers
        .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    if (existing is null)
        return Results.NotFound(new Result<string>("Subscriber not found."));

    existing.IsSubscribed = false;
    await context.SaveChangesAsync(cancellationToken);

    return Results.Ok(new Result<string>("Unsubscribed."));
});

app.MapGet("/getall", async (
    ApplicationDbContext context,
    CancellationToken cancellationToken) =>
{
    var list = await context.Subscribers.ToListAsync(cancellationToken);

    var response = list.Select(x => new SubscriberDto
    {
        Id = x.Id,
        Email = x.Email,
        IsSubscribed = x.IsSubscribed,
        SubscribedAtUtc = x.SubscribedAtUtc
    }).ToList();

    return new Result<List<SubscriberDto>>(response);
});

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}

app.Run();
