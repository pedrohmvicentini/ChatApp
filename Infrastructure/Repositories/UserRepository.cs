using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;

        public async Task<ChatUser> GetOrCreateAsync(string name)
        {
            var existing = await _db.ChatUsers.FirstOrDefaultAsync(u => u.Name == name);
            if (existing != null) return existing;

            var user = new ChatUser(name);
            await _db.ChatUsers.AddAsync(user);
            await _db.SaveChangesAsync();
            return user;
        }
    }
}
