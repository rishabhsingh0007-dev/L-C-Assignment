namespace OrderManagement.Models;

public class OrderItem
{
    public string? ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int AvailableStock { get; set; }

    public decimal LineTotal => Price * Quantity;

    public bool HasValidPriceAndQuantity => Price > 0 && Quantity > 0;

    public bool HasEnoughStock => Quantity <= AvailableStock;

    public void ReduceStock()
    {
        AvailableStock -= Quantity;
    }
}
