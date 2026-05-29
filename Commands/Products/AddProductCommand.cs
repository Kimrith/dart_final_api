using final_dart.Data;
using final_dart.Models.Domain;
using final_dart.Models.DTOs;
using System.Threading.Tasks;

namespace final_dart.Commands.Products
{
    public class AddProductCommand
    {
        private readonly ApplicationDbContext _context;

        public AddProductCommand(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponse> ExecuteAsync(ProductCreateDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                Stock = dto.Stock,
                Qty = dto.Qty,
                ProductDescription = dto.ProductDescription
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new ProductResponse
            {
                Id = product.Id,
                ProductName = product.ProductName,
                Stock = product.Stock,
                Qty = product.Qty,
                ProductDescription = product.ProductDescription
            };
        }
    }
}