namespace CodingTestV3.Api;

public class Order
{
    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime EntryDate { get; set; }
    public List<Product> Products { get; set; } = new();
}

public class Product
{
    public long Id {get;set;} 
    public long OrderId { get; set; }
    public string? ProductName { get; set; }
    public decimal Price { get; set; }
}