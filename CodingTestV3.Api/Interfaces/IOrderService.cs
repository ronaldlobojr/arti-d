
using CodingTestV3.Api.DTO;

namespace CodingTestV3.Api.Interfaces;

public interface IOrderService{

    Task<List<OrderDto>> GetOrdersAsync(int page, int pageSize);

    Task<OrderDetailsDto?> GetOrderByIdAsync(long id);  

    Task<bool> DeleteOrderByIdAsync(long id);

    Task<bool> UpdateOrderbyIdAsync(long id, UpdateOrderDto dto);

} 