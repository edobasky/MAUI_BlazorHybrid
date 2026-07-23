using System.Security.Claims;
using FreshVegCart.API.Services;
using FreshVegCart.Shared;
using FreshVegCart.Shared.DTOs;

namespace FreshVegCart.API.Endpoints
{
    public static class ProductEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/products", async (ProductService service)
                    => Results.Ok(await service.GetProductsAsync())
                    ).Produces<ProductDto[]>()
                    .WithName("Products");
            return app;
        }
    }

    public static class UserEndpoints
    {
        public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
        {
            var userGroup = app.MapGroup("/api/user")
                .RequireAuthorization()
                .WithTags("Users");

            userGroup.MapPost("/addresses", async (AddressDto dto, UserService service, ClaimsPrincipal principal) =>
            {
                return Results.Ok(await service.SaveAddressAsync(dto,principal.GetUserId()));
            })
              .Produces<ApiResult>()
              .WithName("Save-Address");

            userGroup.MapGet("/addresses", async (UserService service, ClaimsPrincipal principal) =>
            {
                return Results.Ok(await service.GetAddresses(principal.GetUserId()));
            })
              .Produces<AddressDto[]>()
              .WithName("Get-Addresses");

            userGroup.MapPost("/change-password", async (ChangePasswordDto dto, UserService service, ClaimsPrincipal principal) =>
            {
                return Results.Ok(await service.ChangePasswordAsync(dto, principal.GetUserId()));
            })
              .Produces<ApiResult>()
              .WithName("Change-Password");
            return app;
        }
    }

}
