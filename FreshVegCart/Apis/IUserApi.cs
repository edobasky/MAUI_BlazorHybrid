using FreshVegCart.Shared.DTOs;
using Refit;

namespace FreshVegCart.Apis
{
    public interface IUserApi
    {
        [Post("/api/user/addresses")]
        Task<ApiResult> SaveAddressAsync(AddressDto dto, int userId);
        [Get("/api/user/addresses")]
        Task<AddressDto[]> GetAddresses(int userId);
        [Post("/api/user/change-password")]
        Task<ApiResult> ChangePasswordAsync(ChangePasswordDto dto, int userId);
    }
}
