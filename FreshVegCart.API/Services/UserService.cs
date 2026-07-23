using FreshVegCart.API.Data;
using FreshVegCart.API.Data.Entities;
using FreshVegCart.Shared.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FreshVegCart.API.Services
{
    public class UserService
    {
        private readonly DataContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(DataContext context,IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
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

        public async Task<ApiResult> ChangePasswordAsync(ChangePasswordDto dto, int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return ApiResult.Fail("User does not exist");

                var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.NewPassword);
                if (verificationResult != PasswordVerificationResult.Success) return ApiResult.Fail("Incorrect password");

                user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                return ApiResult.Fail(ex.Message);
            }
        }
    }
}
