using Microsoft.AspNetCore.Mvc;
using ProductModel = Product.API.Models.Product;

namespace Product.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly List<ProductModel> _products = new()
    {
        new ProductModel(1, "Laptop", 25000),
        new ProductModel(2, "Mouse", 450),
        new ProductModel(3, "Keyboard", 900)
    };

    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(_products);
    }
}