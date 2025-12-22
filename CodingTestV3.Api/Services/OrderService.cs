using Microsoft.EntityFrameworkCore;
using CsvHelper.Configuration;
using CsvHelper;
using Newtonsoft.Json;
using System.Globalization;
using CodingTestV3.Api.DTO;
using CodingTestV3.Api.Interfaces;


namespace CodingTestV3.Api.Services;

public class OrderService : IOrderService
{
     private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<OrderDto>> GetOrdersAsync(int page, int pageSize){

        var orders = await _context.Orders
        .AsNoTracking()
        .OrderByDescending(o => o.EntryDate)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(o => new OrderDto
        {
            Id = o.Id,
            FirstName = o.FirstName,
            LastName = o.LastName,
            EntryDate = o.EntryDate,
            ProductCount = o.Products.Count
        })
        .ToListAsync();
        return orders;
    }

    public async Task<OrderDetailsDto?> GetOrderByIdAsync(long id)
    {
        if (id <= 0)
        throw new ArgumentException("Invalid order ID");

        var result =  await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)   
            .Select(o => new OrderDetailsDto
            {
                Id = o.Id,
                FirstName = o.FirstName,
                LastName = o.LastName,
                EntryDate = o.EntryDate,
                Products = o.Products.Select(p => new ProductDto
                {
                    ProductName = p.ProductName,
                    Price = p.Price
                }).ToList()
            })
            .FirstOrDefaultAsync();
            return result;
    }


    public async Task<bool> DeleteOrderByIdAsync(long id)
    {
        if (id <= 0)
        throw new ArgumentException("Invalid order ID");

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return false;

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateOrderbyIdAsync(long id, UpdateOrderDto dto){

        if (id <= 0)
        throw new ArgumentException("Invalid order ID");

        var order = await _context.Orders.FindAsync(id);

        if (order == null)
            return false;

        order.FirstName = dto.FirstName;
        order.LastName = dto.LastName;
        order.EntryDate = dto.EntryDate;

        await _context.SaveChangesAsync();
        return true;
    }
}
