using OrderManagement.Models;

namespace OrderManagement.Tests;

internal static class SampleOrders
{
    public static OrderRequest Valid()
    {
        return new OrderRequest
        {
            Items =
            [
                new OrderItem
                {
                    ProductName = "Laptop",
                    Price = 50000m,
                    Quantity = 1,
                    AvailableStock = 5
                }
            ],
            CustomerName = "Rahul",
            Email = "rahul@example.com",
            Address = "Patna, Bihar",
            PaymentMethod = "UPI",
            DiscountCode = "SAVE10",
            SendConfirmationEmail = false,
            UpdateInventory = false
        };
    }

    public static OrderRequest AssignmentSample()
    {
        return new OrderRequest
        {
            Items =
            [
                new OrderItem
                {
                    ProductName = "Laptop",
                    Price = 50000m,
                    Quantity = 1,
                    AvailableStock = 5
                },
                new OrderItem
                {
                    ProductName = "Mouse",
                    Price = 1000m,
                    Quantity = 2,
                    AvailableStock = 10
                }
            ],
            CustomerName = "Rahul",
            Email = "rahul@example.com",
            Address = "Patna, Bihar",
            PaymentMethod = "UPI",
            DiscountCode = "SAVE10",
            SendConfirmationEmail = true,
            UpdateInventory = true
        };
    }
}
