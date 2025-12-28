using System.ComponentModel.DataAnnotations;

namespace eCommerce.Api.Models;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }
    [Required(ErrorMessage = "Contact Name is a required field!")]
    [MaxLength(100)]
    public string ContactName { get; set; } = string.Empty;
    [Required(ErrorMessage = "City Name is a required field!")]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    public ICollection<Cart>? Carts { get; set; }
}
