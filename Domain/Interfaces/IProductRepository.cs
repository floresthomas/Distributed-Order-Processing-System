using Distributed_Order_Processing_System.Models;

namespace Distributed_Order_Processing_System.Interfaces;
public interface IProductRepository
{
    Task<Product> GetByIdAsync(Guid id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId);

    Task<IEnumerable<Product>> GetActiveProductsAsync();
    Task<IEnumerable<Product>> GetInStockProductsAsync();
    Task<IEnumerable<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice);

    Task<IEnumerable<Product>> SearchByNameAsync(string name);

    Task SaveAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);

    Task<bool> ExistsAsync(Guid id);
    Task<bool> HasSufficientStockAsync(Guid productId, int requestedQuantity);
}