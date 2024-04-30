using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;


namespace CodingTestV3.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    [HttpGet(Name = "GetOrders")]
    public string Get()
    {
        var orderService = new OrderService();
        return JsonConvert.SerializeObject(orderService.GetAllOrders());
    }

    [HttpGet("GetById/{id}", Name = "GetById")]
    public string GetById([FromRoute] string id)
    {
        var orderService = new OrderService();
        return JsonConvert.SerializeObject(orderService.GetOrderById(long.Parse(id)));
    }
}
