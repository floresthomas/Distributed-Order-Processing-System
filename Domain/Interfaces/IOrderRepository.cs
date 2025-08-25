using Distributed_Order_Processing_System.Models;

namespace Distributed_Order_Processing_System.Interfaces;
public interface IOrderRepository
{
    Task<Order> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId);
    Task SaveAsync(Order order);
    Task DeleteAsync(Guid id);

    Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status);
    Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime from, DateTime to);

    Task<bool> ExistsAsync(Guid id);
    Task UpdateAsync(Order order); 
    Task<int> GetOrderCountByUserAsync(Guid userId);
}
