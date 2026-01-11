namespace Proje.Newsletters.WebAPI.Models;

public sealed class Subscriber
{
    public Subscriber()
    {
        Id = Guid.NewGuid();
        SubscribedAtUtc = DateTime.UtcNow;
        IsSubscribed = true;
    }

    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public bool IsSubscribed { get; set; }
    public DateTime SubscribedAtUtc { get; set; }
}
