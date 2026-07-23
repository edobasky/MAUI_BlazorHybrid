using FreshVegCart.API.Data;
using FreshVegCart.API.Data.Entities;
using FreshVegCart.Shared.DTOs;
using Microsoft.AspNetCore.Identity;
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

    public class AuthService
    {
        private readonly DataContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(DataContext context,IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<ApiResult> RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return ApiResult.Fail("Email already exists");
            }

            var user = new User
            {
                Email = dto.Email,
                Mobile = dto.Mobile,
                Name = dto.Name,
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                // log the Exception
                // Send some user friendly error message to the client
                return ApiResult.Fail(ex.Message);
            }
        }

        public async Task<ApiResult<LoggedInUser>> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.UserName);
            if (user == null)
            {
                return ApiResult<LoggedInUser>.Fail("User does not exist");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash, dto.Password);
            if (verificationResult != PasswordVerificationResult.Success)
            {
                return ApiResult<LoggedInUser>.Fail("Incorrect Password");
            }

            // Generate JWT Token
            var jwt = "JWT _TOKEN";

            var loggedInUser = new LoggedInUser(user.Id, user.Name, user.Email, jwt);
            return ApiResult<LoggedInUser>.Success(loggedInUser);   
        }

    }

    public class UserService
    {
        private readonly DataContext _context;

        public UserService(DataContext context)
        {
            _context = context;
        }

        public async Task<ApiResult> SaveAddressAsync(AddressDto dto, int userId)
        {
            UserAddress? userAddress = null;
            if (dto.Id == 0)
            {
                userAddress = new UserAddress
                {
                    Address = dto.Address,
                    IsDefault = dto.IsDefault,
                    Name = dto.Name,
                    UserId = userId
                };
                _context.UserAddresses.Add(userAddress);
            }
            else
            {
                userAddress = await _context.UserAddresses.FindAsync(dto.Id);
                if (userAddress == null)
                {
                    return ApiResult.Fail("Invalid request");
                }

                userAddress.Address = dto.Address;
                userAddress.Name = dto.Name;
                userAddress.IsDefault = dto.IsDefault;
                _context.UserAddresses.Update(userAddress);
            }
            try
            {
                if (dto.IsDefault)
                {
                    var defaultAddress = await _context.UserAddresses
                             .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault && a.Id != dto.Id);
                    if (defaultAddress is not null)
                    {
                        defaultAddress.IsDefault = false;
                    }
                }
            
                await _context.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                // log exception
                return ApiResult.Fail(ex.Message);
            }
        }
         
        public async Task<AddressDto[]> GetAddresses(int userId) => 
            await _context.UserAddresses
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .Select(x => new AddressDto
            {
                Id = x.Id,
                Address = x.Address,
                IsDefault = x.IsDefault,
                Name = x.Name,
            }).ToArrayAsync();
    }

    public class OrderService
    {
        private readonly DataContext _context;

        public OrderService(DataContext context)
        {
            _context = context;
        }

        public async Task<ApiResult> PlaceOrderAsync(PlaceOrderDto dto,int userId)
        {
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
        public async Task GetUserOrdersAsync(int userId, int startIndex,int pageSize)
        {

        }

        public async Task GetUserOrderItemsAsync(int orderId,int userId)
        {
             
        }

    }
}
