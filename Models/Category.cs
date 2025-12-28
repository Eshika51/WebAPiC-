using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace eCommerce.Api.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }
    [MaxLength(100, ErrorMessage = "Catgeory name cannot exceed 100 characters!")]
    [Required(ErrorMessage = "Catgeory name is a required field!")]
    [DisplayName("Category Name")]
    public string CategoryName { get; set; } = string.Empty;
    [MaxLength(200, ErrorMessage = "Catgeory description cannot exceed 200 characters!")]
    [Required(ErrorMessage = "Catgeory Description is a required field!")]
    [DisplayName("Category Description")]
    public string Description { get; set; } = string.Empty;
    public ICollection<Product>? Products { get; set; }
}
