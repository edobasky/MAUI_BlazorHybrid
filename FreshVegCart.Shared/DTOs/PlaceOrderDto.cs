namespace FreshVegCart.Shared.DTOs
{
    public record PlaceOrderDto(int UserAddressId,string Address,string AddressName, OrderItemSaveDto[] Items);
}
