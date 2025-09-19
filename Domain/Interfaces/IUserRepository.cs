using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<ChatUser> GetOrCreateAsync(string name);
    }
}
