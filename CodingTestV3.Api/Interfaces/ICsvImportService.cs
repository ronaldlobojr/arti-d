namespace CodingTestV3.Api.Interfaces;


public interface ICsvImportService{
    Task ImportOrdersAsync();
    Task ImportProductsAsync();
}