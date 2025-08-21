using System.Xml.Linq;

namespace Distributed_Order_Processing_System.Models;
public class Product
{
    private readonly List<Guid> _categoryIds = new();

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public IReadOnlyList<Guid> CategoryIds => _categoryIds.AsReadOnly();
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Product(string name, string description, decimal price, int quantity)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Price = price > 0 ? price : throw new ArgumentException("Price must be positive");
        StockQuantity = quantity;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("Name cannot be null or empty");

        Name = name;
    }
    public void UpdateDescription(string description)
    {
        if (string.IsNullOrEmpty(description)) throw new ArgumentNullException("Description cannot be null or empty");

        Description = description;
    }
    public void UpdatePrice(decimal price)
    {
        if (price <= 0) { throw new ArgumentException("Price must be positive"); }

        Price = price;
    }
    public void UpdateStockQuantity(int stockQuantity)
    {
        if (stockQuantity < 0) { throw new ArgumentOutOfRangeException(nameof(stockQuantity), "Quantity cannot be negative"); }

        StockQuantity = stockQuantity;
    }
    public void AddToCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException("Category ID cannot be empty");

        if (_categoryIds.Contains(categoryId))
            throw new InvalidOperationException("Product is already in this category");

        _categoryIds.Add(categoryId);
    }
    public void RemoveFromCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException("Category ID cannot be empty");

        if (!_categoryIds.Contains(categoryId))
            throw new InvalidOperationException("Product is not in this category");

        if (_categoryIds.Count == 1)
            throw new ArgumentOutOfRangeException("Product must belong to at least one category");

        _categoryIds.Remove(categoryId);
    }
    public void ReserveStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive");

        if (!IsActive)
            throw new InvalidOperationException("Cannot reserve stock for inactive product");

        if (StockQuantity < quantity)
            throw new InvalidOperationException($"Insufficient stock. Available: {StockQuantity}, Requested: {quantity}");

        StockQuantity -= quantity;
    }
    public bool HasSufficientStock(int requestedQuantity)
    {
        return IsActive && StockQuantity >= requestedQuantity;
    }
    public void Activate()
    {
        IsActive = true;
    }
    public void Deactivate()
    {
        IsActive = false;
    }
}