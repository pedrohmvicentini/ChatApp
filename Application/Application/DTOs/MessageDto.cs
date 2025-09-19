namespace Application.Application.DTOs
{
    public record MessageDto(
        Guid Id,
        Guid SenderId,
        string SenderName,
        string Content,
        DateTimeOffset SentAt
    );
}
