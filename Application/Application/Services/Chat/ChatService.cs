using Application.Application.DTOs;
using Application.Application.Services.Chat.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Application.Application.Services.Chat
{
    public class ChatService : IChatService
    {
        private readonly IMessageRepository _messageRepo;
        private readonly IUserRepository _userRepo;

        public ChatService(IMessageRepository messageRepo, IUserRepository userRepo)
        {
            _messageRepo = messageRepo;
            _userRepo = userRepo;
        }

        public async Task<Guid> EnsureUserAsync(string name)
        {
            var user = await _userRepo.GetOrCreateAsync(name);
            return user.Id;
        }

        public async Task<MessageDto> SendMessageAsync(string senderName, string text)
        {
            var user = await _userRepo.GetOrCreateAsync(senderName);
            var content = new MessageContent(text);
            var message = new Message(user.Id, user.Name, content);
            await _messageRepo.AddAsync(message);
            await _messageRepo.SaveChangesAsync();

            return new MessageDto(message.Id, message.SenderId, message.SenderName, message.Content.Text, message.SentAt);
        }

        public async Task<IEnumerable<MessageDto>> GetLastMessagesAsync(int count = 50)
        {
            var messages = await _messageRepo.GetLastMessagesAsync(count);
            return messages.OrderBy(m => m.SentAt).Select(m => new MessageDto(m.Id, m.SenderId, m.SenderName, m.Content.Text, m.SentAt));
        }
    }
}
