namespace eCommerce.Api.Models;

public class Cart
{
    public int CartId { get; set; }
    public DateTime CartDate { get; set; }
    public int CustomerId { get; set; }
    public ICollection<CartDetail>? CartDetails { get; set; }
    public Customer? Customer { get; set; }
}
