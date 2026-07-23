using FreshVegCart.API.Data;
using FreshVegCart.API.Data.Entities;
using FreshVegCart.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FreshVegCart.API.Services
{
    public class OrderService
    {
        private readonly DataContext _context;

        public OrderService(DataContext context)
        {
            _context = context;
        }

        public async Task<ApiResult> PlaceOrderAsync(PlaceOrderDto dto,int userId)
        {
            if (!dto.Items.Any())
            {
                return ApiResult.Fail("Order must contain items");
            }
            var productIds = dto.Items.Select(i => i.ProductId).ToHashSet();

            var products = await _context.Products
                          .Where(P => productIds.Contains(P.Id))
                          .ToDictionaryAsync(p => p.Id);

            if (products.Count != dto.Items.Length)
            {
                return ApiResult.Fail("Some product are not vailable");
            }

            var orderItems = dto.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                ProductImageUrl = products[i.ProductId].ImageUrl,
                ProductName = products[i.ProductId].Name,
                ProductPrice = products[i.ProductId].Price,
                Unit = products[i.ProductId].Unit,
            }).ToArray();

            var now = DateTime.UtcNow;
            var order = new Order
            {
                Date = now,
                UserAddressId = dto.UserAddressId,
                UserId = userId,
                Address = dto.Address,
                AddressName = dto.AddressName,
                TotalItems = orderItems.Length,
                TotalAmount = orderItems.Sum(oi => oi.Quantity * oi.ProductPrice),
                Items = orderItems
            };

            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                return ApiResult.Fail(ex.Message);
            }
        }
        public async Task<OrderDto[]> GetUserOrdersAsync(int userId, int startIndex,int pageSize)
        {
            var addresss = await _context.Orders.AsNoTracking()
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Id)
                .Skip(startIndex).Take(pageSize)
                .Select(a => new OrderDto
                {
                    Address = a.Address,
                    AddressName = a.AddressName,
                    TotalItems = a.TotalItems,
                    TotalAmount = a.TotalAmount,
                    Id = a.Id,
                    Status = a.Status,
                    Remarks = a.Remarks,
                    Date = a.Date,
                })
                .ToArrayAsync();
            return addresss;
        }

        public async Task<ApiResult<OrderItemDto[]>> GetUserOrderItemsAsync(int orderId,int userId)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                 .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
                return ApiResult<OrderItemDto[]>.Fail("Order not found");

            if (order.UserId != userId)
                return ApiResult<OrderItemDto[]>.Fail("This order does not belong to you");

            var items = order.Items.Select(oi => new OrderItemDto
                                    {
                                        Id = oi.Id,
                                        ProductId = oi.ProductId,
                                        ProductImageUrl = oi.ProductImageUrl,
                                        ProductName = oi.ProductName,
                                        ProductPrice = oi.ProductPrice,
                                        Quantity = oi.Quantity,
                                        Unit = oi.Unit,
                                    }).ToArray();

            return ApiResult<OrderItemDto[]>.Success(items);

        }

    }
}
