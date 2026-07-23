using System.Security.Claims;
using FreshVegCart.API.Services;
using FreshVegCart.Shared;
using FreshVegCart.Shared.DTOs;

namespace FreshVegCart.API.Endpoints
{
    public static class OrderEndpoints
    {
        public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
        {
            var orderGroup = app.MapGroup("/api/orders")
                .RequireAuthorization()
                .WithTags("Orders");

            orderGroup.MapPost("/place-order", 
                async (PlaceOrderDto dto, OrderService service, ClaimsPrincipal principal) =>
            {
                return Results.Ok(await service.PlaceOrderAsync(dto, principal.GetUserId()));
            })
                .Produces<ApiResult>()
                .WithName("Place-Order");

            orderGroup.MapGet("/users/{userId:int}",
                async (int userId, int startIndex,int pageSize,OrderService service,ClaimsPrincipal principal) =>
                {
                    if (userId != principal.GetUserId()) return Results.Unauthorized();
                    return Results.Ok(await service.GetUserOrdersAsync(principal.GetUserId(),startIndex,pageSize));
                })
                .Produces<OrderDto[]>()
                .WithName("Get-User-Orders");

            orderGroup.MapGet("/users/{userId:int}/orders/{orderId:int}/items",
             async (int userId,int orderId ,OrderService service, ClaimsPrincipal principal) =>
             {
                 if (userId != principal.GetUserId()) return Results.Unauthorized();
                 return Results.Ok(await service.GetUserOrderItemsAsync(principal.GetUserId(), orderId));
             })
             .Produces<OrderItemDto[]>()
             .WithName("Get-User-Orders-items");
            return app;
        }
    }

}
