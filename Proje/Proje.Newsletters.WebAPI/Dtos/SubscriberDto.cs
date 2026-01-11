namespace Proje.Newsletters.WebAPI.Dtos;

public sealed record SubscriberDto
{
    public Guid Id { get; init; }
    public string Email { get; init; } = default!;
    public bool IsSubscribed { get; init; }
    public DateTime SubscribedAtUtc { get; init; }
}
