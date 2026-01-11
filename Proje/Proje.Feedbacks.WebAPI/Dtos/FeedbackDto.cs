namespace Proje.Feedbacks.WebAPI.Dtos;

public sealed record FeedbackDto
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string Subject { get; init; } = default!;
    public string Message { get; init; } = default!;
    public string Status { get; init; } = default!;
    public DateTime CreatedAtUtc { get; init; }
}
