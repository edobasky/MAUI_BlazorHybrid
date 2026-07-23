using System.ComponentModel.DataAnnotations;

namespace FreshVegCart.API.Data.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(20)]
        public string Name { get; set; }
        [Required,MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(20)]
        public string Mobile { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        public ICollection<UserAddress> UserAddresses { get; set; }
    }
    
}
