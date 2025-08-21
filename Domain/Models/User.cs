namespace Distributed_Order_Processing_System.Models;
public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Address { get; private set; }
    public string City { get; private set; }
    public string Country { get; private set; }
    public string PostalCode { get; private set; }

    public User(string name, string address, string city, string country)
    {
        Id = Guid.NewGuid();
        Name = name;
        Address = address;
        City = city;
        Country = country;
    }

    public void ChangeName(string name)
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("Name cannot be null or empty");

        Name = name;
    }
    public void ChangeAddress(string address)
    {
        if (string.IsNullOrEmpty(address)) throw new ArgumentNullException("Address cannot be null or empty");

        Address = address;
    }
    public void ChangeCity(string city)
    {
        if (string.IsNullOrEmpty(city)) throw new ArgumentNullException("City cannot be null or empty");

        Address = city;

    }
    public void ChangeCounty(string country)
    {
        if (string.IsNullOrEmpty(country)) throw new ArgumentNullException("Country cannot be null or empty");

        Country = country;
    }
}
