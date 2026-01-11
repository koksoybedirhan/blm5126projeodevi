using Microsoft.EntityFrameworkCore;
using Proje.Feedbacks.WebAPI.Context;
using Proje.Feedbacks.WebAPI.Dtos;
using Proje.Feedbacks.WebAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql"));
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/create", async (CreateFeedbackDto request, ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.FullName) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        string.IsNullOrWhiteSpace(request.Subject) ||
        string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new Result<string>("FullName, Email, Subject and Message are required."));
    }

    Feedback feedback = new()
    {
        FullName = request.FullName.Trim(),
        Email = request.Email.Trim(),
        Subject = request.Subject.Trim(),
        Message = request.Message.Trim()
    };

    await context.Feedbacks.AddAsync(feedback, cancellationToken);
    await context.SaveChangesAsync(cancellationToken);

    return Results.Ok(new Result<string>("Your message has been received. Thank you!"));
});

app.MapGet("/getall", async (ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    var feedbacks = await context.Feedbacks
        .OrderByDescending(f => f.CreatedAtUtc)
        .ToListAsync(cancellationToken);

    var response = feedbacks.Select(f => new FeedbackDto
    {
        Id = f.Id,
        FullName = f.FullName,
        Email = f.Email,
        Subject = f.Subject,
        Message = f.Message,
        Status = f.Status,
        CreatedAtUtc = f.CreatedAtUtc
    }).ToList();

    return new Result<List<FeedbackDto>>(response);
});

app.MapGet("/get/{id:guid}", async (Guid id, ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    var feedback = await context.Feedbacks.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    if (feedback is null)
        return Results.NotFound(new Result<string>("Feedback not found."));

    var dto = new FeedbackDto
    {
        Id = feedback.Id,
        FullName = feedback.FullName,
        Email = feedback.Email,
        Subject = feedback.Subject,
        Message = feedback.Message,
        Status = feedback.Status,
        CreatedAtUtc = feedback.CreatedAtUtc
    };

    return Results.Ok(new Result<FeedbackDto>(dto));
});

app.MapPut("/setstatus/{id:guid}", async (Guid id, string status, ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    var feedback = await context.Feedbacks.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    if (feedback is null)
        return Results.NotFound(new Result<string>("Feedback not found."));

    if (string.IsNullOrWhiteSpace(status))
        return Results.BadRequest(new Result<string>("Status is required."));

    feedback.Status = status.Trim();
    await context.SaveChangesAsync(cancellationToken);

    return Results.Ok(new Result<string>("Status updated."));
});

using (var scoped = app.Services.CreateScope())
{
    var srv = scoped.ServiceProvider;
    var context = srv.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}

app.Run();
