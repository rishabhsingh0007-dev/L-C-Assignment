using OrderManagement.Models;
using OrderManagement.Validation;
using Xunit;

namespace OrderManagement.Tests;

public class OrderValidatorTests
{
    private readonly OrderValidator _validator = new();

    [Fact]
    public void Validate_ValidOrder_DoesNotThrow()
    {
        var request = SampleOrders.Valid();

        var exception = Record.Exception(() => _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_NoItems_ThrowsEmptyItemsMessage()
    {
        var request = SampleOrders.Valid();
        request.Items = [];

        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));

        Assert.Equal("Order items cannot be empty.", exception.Message);
    }

    [Fact]
    public void Validate_MissingCustomerName_ThrowsRequiredMessage()
    {
        var request = SampleOrders.Valid();
        request.CustomerName = "";

        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));

        Assert.Equal("Customer name is required.", exception.Message);
    }

    [Fact]
    public void Validate_MissingEmail_ThrowsRequiredMessage()
    {
        var request = SampleOrders.Valid();
        request.Email = "";

        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));

        Assert.Equal("Email is required.", exception.Message);
    }

    [Fact]
    public void Validate_MissingAddress_ThrowsRequiredMessage()
    {
        var request = SampleOrders.Valid();
        request.Address = "";

        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));

        Assert.Equal("Address is required.", exception.Message);
    }

    [Fact]
    public void Validate_UnsupportedPaymentMethod_ThrowsInvalidPaymentMessage()
    {
        var request = SampleOrders.Valid();
        request.PaymentMethod = "Bitcoin";

        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));

        Assert.Equal("Invalid payment method.", exception.Message);
    }

    [Fact]
    public void Validate_InvalidProductDetails_ThrowsInvalidProductMessage()
    {
        var request = SampleOrders.Valid();
        request.Items![0].Quantity = 0;

        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));

        Assert.Equal("Invalid product details.", exception.Message);
    }

    [Fact]
    public void Validate_InsufficientStock_ThrowsStockMessage()
    {
        var request = SampleOrders.Valid();
        request.Items![0].Quantity = 100;
        request.Items[0].AvailableStock = 5;

        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));

        Assert.Equal("Insufficient stock for Laptop", exception.Message);
    }
}
