using final_dart.Data;
using final_dart.Models.DTOs;
using System.Threading.Tasks;

namespace final_dart.Commands.Products
{
    public class UpdateProductCommand
    {
        private readonly ApplicationDbContext _context;

        public UpdateProductCommand(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExecuteAsync(int id, ProductCreateDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.ProductName = dto.ProductName;
            product.Stock = dto.Stock;
            product.Qty = dto.Qty;
            product.ProductDescription = dto.ProductDescription;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}