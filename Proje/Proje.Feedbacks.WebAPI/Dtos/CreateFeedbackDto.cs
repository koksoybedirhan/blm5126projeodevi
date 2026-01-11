namespace Proje.Feedbacks.WebAPI.Dtos;

public sealed record CreateFeedbackDto(
    string FullName,
    string Email,
    string Subject,
    string Message
);
