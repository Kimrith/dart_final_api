using Microsoft.AspNetCore.Mvc;
using final_dart.Commands.Products;
using final_dart.Queries.Products;
using final_dart.Models.DTOs;
using System.Threading.Tasks;

namespace final_dart.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AddProductCommand _addProductCommand;
        private readonly UpdateProductCommand _updateProductCommand;
        private readonly DeleteProductCommand _deleteProductCommand;
        private readonly GetAllProductsQuery _getAllProductsQuery;

        public ProductsController(
            AddProductCommand addProductCommand,
            UpdateProductCommand updateProductCommand,
            DeleteProductCommand deleteProductCommand,
            GetAllProductsQuery getAllProductsQuery)
        {
            _addProductCommand = addProductCommand;
            _updateProductCommand = updateProductCommand;
            _deleteProductCommand = deleteProductCommand;
            _getAllProductsQuery = getAllProductsQuery;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _getAllProductsQuery.ExecuteAsync();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
        {
            var result = await _addProductCommand.ExecuteAsync(dto);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductCreateDto dto)
        {
            var success = await _updateProductCommand.ExecuteAsync(id, dto);
            if (!success) return NotFound(new { message = "Product not found" });
            return Ok(new { message = "Product updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _deleteProductCommand.ExecuteAsync(id);
            if (!success) return NotFound(new { message = "Product not found" });
            return Ok(new { message = "Product deleted successfully" });
        }
    }
}