namespace OrderManagement.Models;

public class OrderRequest
{
    public List<OrderItem>? Items { get; set; }
    public string? CustomerName { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? PaymentMethod { get; set; }
    public string? DiscountCode { get; set; }
    public bool SendConfirmationEmail { get; set; }
    public bool UpdateInventory { get; set; }
}
