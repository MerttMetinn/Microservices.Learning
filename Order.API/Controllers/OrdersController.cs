using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Order.API.Controllers;

public record CreateOrderRequest(List<int> ProductIds);

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    // IHttpClientFactory'yi constructor üzerinden enjekte ediyoruz.
    public OrdersController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var client = _httpClientFactory.CreateClient();

        var response = await client.GetAsync("http://localhost:5202/api/products");

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode(500, "Product service is not available.");
        }
        var responseBody = await response.Content.ReadAsStringAsync();
       

        var allProducts = JsonSerializer.Deserialize<List<Models.Product>>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (allProducts == null)
        {
            return StatusCode(500, "Failed to deserialize products.");
        }

        var orderedProducts = allProducts.Where(p => request.ProductIds.Contains(p.Id)).ToList();
        var totalAmount = orderedProducts.Sum(p => p.Price);
        var newOrder = new Models.Order(
            Id: new Random().Next(1, 1000),
            ProductIds: request.ProductIds,
            TotalAmount: totalAmount
        );

        return Ok(newOrder);
    }
}