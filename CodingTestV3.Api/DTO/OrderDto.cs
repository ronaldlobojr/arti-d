namespace CodingTestV3.Api.DTO;

public class OrderDto
{
    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime EntryDate { get; set; }
    public int ProductCount { get; set; }
}

public class OrderDetailsDto
{
    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime EntryDate { get; set; }
    public List<ProductDto> Products { get; set; } = new(); 
}
