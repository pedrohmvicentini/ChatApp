using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly AppDbContext _db;
        public MessageRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Message message)
        {
            await _db.Messages.AddAsync(message);
        }

        public async Task<IEnumerable<Message>> GetLastMessagesAsync(int count)
        {
            return await _db.Messages.OrderByDescending(m => m.SentAt).Take(count).AsNoTracking().ToListAsync();
        }

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}
