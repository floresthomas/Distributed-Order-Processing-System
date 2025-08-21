namespace Distributed_Order_Processing_System.Models;
public enum OrderStatus
{
    Pending, 
    Processing,
    Shipped,
    Delivered,
    Cancelled,
    Failed
}
public class Order
{
    private readonly List<OrderItem> _items = new();
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(x => x.Subtotal);
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Order(Guid userId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItem(OrderItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item), "Item cannot be null");

        if (Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException("Cannot add items to processed orders");
        }

        if (_items.Count >= 10) throw new InvalidOperationException("Maximum 10 items per order");

        _items.Add(item);
    }

    public void RemoveItem(Guid itemId)
    {
        if (itemId == Guid.Empty) throw new ArgumentException("ItemId cannot be empty", nameof(itemId));

        var itemToRemove = _items.FirstOrDefault(x => x.ProductId == itemId);

        if(itemToRemove == null) throw new InvalidOperationException("Item not found in order");

        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot remove items from processed orders");

        _items.Remove(itemToRemove);
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        if (!Enum.IsDefined(typeof(OrderStatus), newStatus))
            throw new ArgumentException("Invalid order status");

        switch (Status)
        {
            case OrderStatus.Failed:
                throw new InvalidOperationException("Failed orders cannot change status");

            case OrderStatus.Delivered:
                throw new InvalidOperationException("Delivered orders cannot change status");

            case OrderStatus.Pending:
                if (newStatus != OrderStatus.Processing && newStatus != OrderStatus.Failed)
                    throw new InvalidOperationException("Pending orders can only move to Processing or Failed");
                break;

            case OrderStatus.Processing:
                if (newStatus != OrderStatus.Shipped && newStatus != OrderStatus.Failed)
                    throw new InvalidOperationException("Processing orders can only move to Shipped or Failed");
                break;

            case OrderStatus.Shipped:
                if (newStatus != OrderStatus.Delivered)
                    throw new InvalidOperationException("Shipped orders can only move to Delivered");
                break;
        }

        Status = newStatus;
    }

    public void UpdateItemQuantity(Guid productId, int newQuantity)
    {
        if (productId == Guid.Empty) throw new ArgumentException("ProductId cannot be empty", nameof(productId));

        if (newQuantity <= 0) throw new ArgumentOutOfRangeException("Quantity must be positive");

        var item = _items.FirstOrDefault(x => x.ProductId == productId);

        if (item == null) throw new InvalidOperationException("Item not found");

        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot update processed orders");

        item.UpdateQuantity(newQuantity);
    }
}
