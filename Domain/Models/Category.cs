
namespace Distributed_Order_Processing_System.Models;
public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    public Category (string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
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
}
