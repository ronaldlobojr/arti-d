using CsvHelper.Configuration;
using CsvHelper;
using Newtonsoft.Json;
using System.Globalization;

namespace CodingTestV3.Api;

public class OrderService
{
    public List<Order> GetAllOrders()
    {
        var csvConfig = new CsvConfiguration(CultureInfo.CurrentCulture)
        {
            HasHeaderRecord = false,
            Comment = '#',
            AllowComments = true,
            Delimiter = ",",
        };

        var csvData = Directory.GetCurrentDirectory() + "\\bin\\Debug\\net8.0\\Data\\CSVData.csv";
        var csvOrderData = Directory.GetCurrentDirectory() + "\\bin\\Debug\\net8.0\\Data\\CSVProductData.csv";

        var allProducts = new List<Product>();
        var allOrders = new List<Order>();

        using var streamReaderOrder = System.IO.File.OpenText(csvOrderData);
        using var csvReaderOrder = new CsvReader(streamReaderOrder, csvConfig);

        while (csvReaderOrder.Read())
        {
            var productsItem = new Product
            {
                OrderId = long.Parse(csvReaderOrder.GetField(0)),
                ProductName = csvReaderOrder.GetField(1),
                Price = decimal.Parse(csvReaderOrder.GetField(2))
            };

            allProducts.Add(productsItem);
        }

        using var streamReader = System.IO.File.OpenText(csvData);
        using var csvReader = new CsvReader(streamReader, csvConfig);

        while (csvReader.Read())
        {
            var orderItem = new Order
            {
                Id = long.Parse(csvReader.GetField(0)),
                FirstName = csvReader.GetField(1),
                LastName = csvReader.GetField(2),
                EntryDate = DateTime.Parse(csvReader.GetField(3)),
                Products = allProducts.Where(a => a.OrderId == long.Parse(csvReader.GetField(0))).ToList()
            };

            allOrders.Add(orderItem);
        }

        return allOrders;
    }

    public Order GetOrderById(long id)
    {
        var allOrders = GetAllOrders();
        return allOrders.Where(a => a.Id == id).First();
    }
}
