using System.ComponentModel.DataAnnotations;
using FreshVegCart.Shared.Constants;

namespace FreshVegCart.Shared.DTOs
{
    public class  LoginDto
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
