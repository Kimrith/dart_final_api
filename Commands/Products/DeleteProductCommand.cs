using final_dart.Data;
using System.Threading.Tasks;

namespace final_dart.Commands.Products
{
    public class DeleteProductCommand
    {
        private readonly ApplicationDbContext _context;

        public DeleteProductCommand(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}