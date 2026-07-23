using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FreshVegCart.Shared.DTOs
{
    public record PlaceOrderDto(int UserAddressId,string Address,string AddressName, OrderItemSaveDto[] Items);

    public class ChangePasswordDto
    {
        [Required]
        public string CurrentPassword { get; set; }
        [Required]
        public string NewPassword { get; set; }

        [JsonIgnore]
        [Required, Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; }
    }
}
