using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using webapı1.services;

namespace webapı1.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        try
        {
            var products = await _productService.GetProductsAsync();
            return Ok(products); // Return the list of products with a 200 OK status
        }
        catch (Exception ex)
        {
            return BadRequest($"Hata: {ex.Message}"); // Return a 400 Bad Request if there's an error
        }
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct([FromBody] ProductDto dto)
    {
        _logger.LogInformation("AddProduct çağrıldı. Gelen veri: {@dto}", dto);

        try
        {
            await _productService.AddProductAsync(dto);
            _logger.LogInformation("Ürün başarıyla eklendi.");
            return Ok("Ürün başarıyla eklendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ürün eklenirken hata oluştu.");
            return BadRequest($"Hata: {ex.Message}");
        }
    }
}
