using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FreshVegCart.Shared.DTOs;
using Refit;

namespace FreshVegCart.Apis
{
    public interface IProductApi
    {
        [Get("/api/products")]
        Task<ProductDto[]> GetProductsAsync();
    }
}
