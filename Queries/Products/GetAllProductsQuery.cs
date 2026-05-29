using final_dart.Data;
using final_dart.Models.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace final_dart.Queries.Products
{
    public class GetAllProductsQuery
    {
        private readonly ApplicationDbContext _context;

        public GetAllProductsQuery(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductResponse>> ExecuteAsync()
        {
            return await _context.Products
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    ProductName = p.ProductName,
                    Stock = p.Stock,
                    Qty = p.Qty,
                    ProductDescription = p.ProductDescription
                })
                .ToListAsync();
        }
    }
}