using OrderManagement.Pricing;
using Xunit;

namespace OrderManagement.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Fact]
    public void Calculate_Save10_ReturnsTenPercent()
    {
        var discount = _calculator.Calculate(52000m, "SAVE10");

        Assert.Equal(5200m, discount);
    }

    [Fact]
    public void Calculate_Save20_ReturnsTwentyPercent()
    {
        var discount = _calculator.Calculate(52000m, "SAVE20");

        Assert.Equal(10400m, discount);
    }

    [Fact]
    public void Calculate_Welcome_ReturnsFivePercent()
    {
        var discount = _calculator.Calculate(52000m, "WELCOME");

        Assert.Equal(2600m, discount);
    }

    [Fact]
    public void Calculate_UnknownCode_ReturnsZero()
    {
        var discount = _calculator.Calculate(52000m, "NONE");

        Assert.Equal(0m, discount);
    }
}
