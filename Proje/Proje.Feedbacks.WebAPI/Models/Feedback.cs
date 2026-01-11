namespace Proje.Feedbacks.WebAPI.Models;

public sealed class Feedback
{
    public Feedback()
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
        Status = "New";
    }

    public Guid Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public string Message { get; set; } = default!;
    public DateTime CreatedAtUtc { get; set; }
    public string Status { get; set; } = default!;
}
