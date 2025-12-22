using CsvHelper;
using CsvHelper.Configuration;

namespace CodingTestV3.Api;


public class OrderCsvModel
{
    public long Id{get;set;}
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime EntryDate { get; set; }
}

public sealed class OrderCsvMap : ClassMap<OrderCsvModel>
{
    public OrderCsvMap()
    {
        Map(m => m.Id).Index(0);
        Map(m => m.FirstName).Index(1);
        Map(m => m.LastName).Index(2);
        Map(m => m.EntryDate)
            .Index(3)
            .TypeConverterOption.Format("d/M/yyyy h:mm:ss tt");
    }
}

public class ProductCsvModel{

    public long OrderId{get;set;}
    public string? ProductName { get; set; }
    public decimal Price { get; set; } 
}


public class ProductCsvMap : ClassMap<ProductCsvModel>
{
    public ProductCsvMap()
    {
        Map(m => m.OrderId).Index(0);
        Map(m => m.ProductName).Index(1);
        Map(m => m.Price).Index(2);
    }
}