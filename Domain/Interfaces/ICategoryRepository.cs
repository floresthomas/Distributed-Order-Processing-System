using Distributed_Order_Processing_System.Models;

namespace Distributed_Order_Processing_System.Interfaces;

public interface ICategoryRepository
{
    Task<Category> GetByIdAsync(Guid id);
    Task<IEnumerable<Category>> GetAllActiveAsync();
    Task SaveAsync(Category category);
    Task<bool> ExistsAsync(Guid id);
    Task DeleteAsync(Guid id);
}
