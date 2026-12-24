
using ContactManagement.DAL.Entities;

namespace ContactManagement.DAL.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task AddAsync(User user);

        // Forgot Password
        Task UpdateAsync(User user);
    }
}
