using FreshVegCart.API.Data;
using FreshVegCart.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FreshVegCart.API.Services
{
    public class ProductService
    {
        private readonly DataContext _context;

        public ProductService(DataContext context)
        {
            _context = context;
        }

        public async Task<ProductDto[]> GetProductsAsync() => 
            await _context.Products.AsNoTracking().Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Unit = p.Unit,
            }).ToArrayAsync();
    }
}
