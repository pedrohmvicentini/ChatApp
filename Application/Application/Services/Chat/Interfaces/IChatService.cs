using Application.Application.DTOs;

namespace Application.Application.Services.Chat.Interfaces
{
    public interface IChatService
    {
        Task<MessageDto> SendMessageAsync(string senderName, string text);
        Task<IEnumerable<MessageDto>> GetLastMessagesAsync(int count = 50);
        Task<Guid> EnsureUserAsync(string name);
    }
}
