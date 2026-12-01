using FinalWeb.Models.DTOs.Requests;
using FinalWeb.Models.DTOs.Responses;
using FinalWeb.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace FinalWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetMyProducts()
        {
            int restaurantId = Int32.Parse(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Contains("nameidentifier"))!.Value);

            return Ok(_productService.GetProductsByRestaurant(restaurantId));
        }

        [HttpGet("export")]
        public IActionResult ExportMenu()
        {
            int restaurantId = Int32.Parse(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Contains("nameidentifier"))!.Value);

            string csv = _productService.ExportMenu(restaurantId);
            if (string.IsNullOrEmpty(csv))
            {
                return BadRequest("No tenés productos para exportar");
            }

            byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray(); //convierte el texto a bytes(cod.utf-8) + marca BOM p excel. Junta estas 2 cosas y las mete en bytes[]
            return File(bytes, "text/csv", "menu.csv"); //200 + el archivo, el tipo, y el nombre
        }

        [HttpGet("/api/restaurants/{restaurantId}/products")]
        [AllowAnonymous]
        public IActionResult GetProductsByRestaurant(int restaurantId)
        {
            return Ok(_productService.GetProductsByRestaurant(restaurantId));
        }

        [HttpGet("/api/categories/{categoryId}/products")]
        [AllowAnonymous]
        public IActionResult GetProductsByCategory(int categoryId)
        {
            return Ok(_productService.GetProductsByCategory(categoryId));
        }

        [HttpGet("{productId}")]
        [AllowAnonymous]
        public IActionResult GetProductById(int productId)
        {
            if (productId <= 0)
            {
                return BadRequest("El ID debe ser mayor a 0");
            }

            ProductDto? product = _productService.GetProductById(productId);
            if (product is null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(CreateProductDto dto)
        {
            int restaurantId = Int32.Parse(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Contains("nameidentifier"))!.Value);

            ProductDto? created = _productService.CreateProduct(dto, restaurantId);
            if (created is null)
            {
                return BadRequest("La categoría no existe o no pertenece a tu restaurante");
            }
            return Created("Created", created);
        }

        [HttpPut("{productId}")]
        public IActionResult UpdateProduct(int productId, CreateProductDto dto)
        {
            int restaurantId = Int32.Parse(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Contains("nameidentifier"))!.Value);

            bool updated = _productService.UpdateProduct(productId, dto, restaurantId);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{productId}")]
        public IActionResult DeleteProduct(int productId)
        {
            int restaurantId = Int32.Parse(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Contains("nameidentifier"))!.Value);

            bool deleted = _productService.DeleteProduct(productId, restaurantId);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPut("{productId}/discount")]
        public IActionResult UpdateDiscount(int productId, UpdateDiscountDto dto)
        {
            int restaurantId = Int32.Parse(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Contains("nameidentifier"))!.Value);

            bool updated = _productService.UpdateDiscount(productId, dto, restaurantId);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPut("{productId}/happy-hour")]
        public IActionResult UpdateHappyHour(int productId, UpdateHappyHourDto dto)
        {
            int restaurantId = Int32.Parse(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Contains("nameidentifier"))!.Value);

            bool updated = _productService.UpdateHappyHour(productId, dto, restaurantId);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}