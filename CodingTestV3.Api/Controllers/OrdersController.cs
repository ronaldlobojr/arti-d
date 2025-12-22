using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CodingTestV3.Api.Interfaces;
using CodingTestV3.Api.Services;
using CodingTestV3.Api.DTO;


namespace CodingTestV3.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet(Name = "GetOrders")]
    public async Task<IActionResult> Get(int page =1, int pageSize=20)
    {
        var orders = await _orderService.GetOrdersAsync(page, pageSize);
        return Ok(orders);
    }

    [HttpGet("GetById/{id}", Name = "GetById")]
    public async Task<IActionResult> GetById([FromRoute] long id)
    {
       var orderDetails = await _orderService.GetOrderByIdAsync(id);
       return Ok(orderDetails);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _orderService.DeleteOrderByIdAsync(id);

        if (!deleted)
            return NotFound($"Order with id {id} not found");

        return Ok($"Order with id {id} deleted successfully !"); 
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateOrderDto dto)
    {
        var updated = await _orderService.UpdateOrderbyIdAsync(id, dto);

       if (!updated)
            return NotFound($"Order with id {id} not found");

        return Ok($"Order with id {id} updated successfully !"); 
    }

}
