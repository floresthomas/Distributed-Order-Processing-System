using Distributed_Order_Processing_System.Models;

namespace Distributed_Order_Processing_System.Interfaces;
public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid id);
    Task<User> GetByEmailAsync(string email);

    Task SaveAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(Guid id);

    Task<bool> ExistsAsync(Guid id);
    Task<bool> EmailExistsAsync(string email);

    Task<IEnumerable<User>> GetActiveUsersAsync();
    Task<User> GetUserWithOrdersAsync(Guid userId);
}
