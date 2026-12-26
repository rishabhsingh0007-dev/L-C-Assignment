using OrderManagement.Models;

namespace OrderManagement.Validation;

public class OrderValidator
{
    private static readonly string[] SupportedPaymentMethods = ["Cash", "Card", "UPI"];

    public void Validate(OrderRequest request)
    {
        EnsureHasItems(request);
        EnsureCustomerDetailsPresent(request);
        EnsurePaymentMethodSupported(request.PaymentMethod);
        EnsureItemsCanBeOrdered(request.Items!);
    }

    private static void EnsureHasItems(OrderRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            throw new OrderValidationException("Order items cannot be empty.");
        }
    }

    private static void EnsureCustomerDetailsPresent(OrderRequest request)
    {
        EnsureProvided(request.CustomerName, "Customer name");
        EnsureProvided(request.Email, "Email");
        EnsureProvided(request.Address, "Address");
    }

    private static void EnsureProvided(string? value, string fieldName)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new OrderValidationException($"{fieldName} is required.");
        }
    }

    private static void EnsurePaymentMethodSupported(string? paymentMethod)
    {
        if (paymentMethod == null || !SupportedPaymentMethods.Contains(paymentMethod))
        {
            throw new OrderValidationException("Invalid payment method.");
        }
    }

    private static void EnsureItemsCanBeOrdered(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            EnsureItemCanBeOrdered(item);
        }
    }

    private static void EnsureItemCanBeOrdered(OrderItem item)
    {
        if (!item.HasValidPriceAndQuantity)
        {
            throw new OrderValidationException("Invalid product details.");
        }

        if (!item.HasEnoughStock)
        {
            throw new OrderValidationException($"Insufficient stock for {item.ProductName}");
        }
    }
}
