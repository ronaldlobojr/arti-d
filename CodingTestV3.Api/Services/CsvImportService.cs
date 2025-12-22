using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using CodingTestV3.Api.Interfaces;

namespace CodingTestV3.Api;

public class CsvImportService : ICsvImportService
{
    private readonly AppDbContext _context;

    public CsvImportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task ImportOrdersAsync()
    {
   
        if (_context.Orders.Any())
            return;

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false
        };

        using var reader = new StreamReader("CSVData/CSVData.csv");
        using var csv = new CsvReader(reader, config);

        csv.Context.RegisterClassMap<OrderCsvMap>();

        var records = csv.GetRecords<OrderCsvModel>().ToList();

   
        var orders = records.Select(r => new Order
        {
            Id = r.Id,
            FirstName = r.FirstName,
            LastName = r.LastName,
            EntryDate = r.EntryDate
        }).ToList();

 
        _context.Orders.AddRange(orders);
        await _context.SaveChangesAsync();
    }

    public async Task ImportProductsAsync()
{
    if (_context.Products.Any())
        return;

    var config = new CsvConfiguration(CultureInfo.InvariantCulture)
    {
        HasHeaderRecord = false
    };

    using var reader = new StreamReader("CSVData/CSVProductData.csv");
    using var csv = new CsvReader(reader, config);

    csv.Context.RegisterClassMap<ProductCsvMap>();

    var records = csv.GetRecords<ProductCsvModel>().ToList();

    var products = records.Select(r => new Product
    {
        OrderId = r.OrderId,
        ProductName = r.ProductName,
        Price = r.Price
    }).ToList();

    _context.Products.AddRange(products);
    await _context.SaveChangesAsync();
}

}
