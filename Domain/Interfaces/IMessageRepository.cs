using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IMessageRepository
    {
        Task AddAsync(Message message);
        Task<IEnumerable<Message>> GetLastMessagesAsync(int count);
        Task SaveChangesAsync();
    }
}
