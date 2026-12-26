namespace OrderManagement.Pricing;

public class DiscountCalculator
{
    public decimal Calculate(decimal subtotal, string? discountCode)
    {
        if (discountCode == "SAVE10")
        {
            return subtotal * 0.10m;
        }

        if (discountCode == "SAVE20")
        {
            return subtotal * 0.20m;
        }

        if (discountCode == "WELCOME")
        {
            return subtotal * 0.05m;
        }

        return 0m;
    }
}
