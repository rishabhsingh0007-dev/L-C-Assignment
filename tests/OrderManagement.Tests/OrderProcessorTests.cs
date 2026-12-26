using OrderManagement.History;
using OrderManagement.Models;
using OrderManagement.Notifications;
using OrderManagement.Pricing;
using OrderManagement.Printing;
using OrderManagement.Processing;
using OrderManagement.Validation;
using Xunit;

namespace OrderManagement.Tests;

public class OrderProcessorTests
{
    [Fact]
    public void ProcessOrder_SampleOrder_ReturnsSubtotalMinusDiscount()
    {
        var processor = CreateProcessor(out _, out _, out _);
        var request = SampleOrders.AssignmentSample();

        var total = processor.ProcessOrder(request);

        Assert.Equal(46800m, total);
    }

    [Fact]
    public void ProcessOrder_InvalidOrder_PrintsMessageAndReturnsZero()
    {
        var processor = CreateProcessor(out var output, out _, out _);
        var request = SampleOrders.AssignmentSample();
        request.Items = [];

        var total = processor.ProcessOrder(request);

        Assert.Equal(0m, total);
        Assert.Contains("Order items cannot be empty.", output.ToString());
        Assert.DoesNotContain("Order processed successfully.", output.ToString());
    }

    [Fact]
    public void ProcessOrder_WhenInventoryUpdateRequested_ReducesStock()
    {
        var processor = CreateProcessor(out _, out _, out _);
        var request = SampleOrders.AssignmentSample();
        request.UpdateInventory = true;

        processor.ProcessOrder(request);

        Assert.Equal(4, request.Items![0].AvailableStock);
        Assert.Equal(8, request.Items[1].AvailableStock);
    }

    [Fact]
    public void ProcessOrder_WhenInventoryUpdateNotRequested_KeepsStock()
    {
        var processor = CreateProcessor(out _, out _, out _);
        var request = SampleOrders.AssignmentSample();
        request.UpdateInventory = false;

        processor.ProcessOrder(request);

        Assert.Equal(5, request.Items![0].AvailableStock);
        Assert.Equal(10, request.Items[1].AvailableStock);
    }

    [Fact]
    public void ProcessOrder_WhenEmailRequested_PrintsConfirmationLines()
    {
        var processor = CreateProcessor(out var output, out _, out _);
        var request = SampleOrders.AssignmentSample();
        request.SendConfirmationEmail = true;

        processor.ProcessOrder(request);

        Assert.Contains("Sending confirmation email to rahul@example.com", output.ToString());
        Assert.Contains("Email sent successfully.", output.ToString());
    }

    [Fact]
    public void ProcessOrder_WhenEmailNotRequested_SkipsConfirmationLines()
    {
        var processor = CreateProcessor(out var output, out _, out _);
        var request = SampleOrders.AssignmentSample();
        request.SendConfirmationEmail = false;

        processor.ProcessOrder(request);

        Assert.DoesNotContain("Sending confirmation email to", output.ToString());
    }

    [Fact]
    public void ProcessOrder_ValidOrder_WritesHistoryLine()
    {
        var processor = CreateProcessor(out _, out var historyStore, out _);
        var request = SampleOrders.AssignmentSample();

        processor.ProcessOrder(request);

        Assert.Single(historyStore.Lines);
        Assert.Contains(",Rahul,rahul@example.com,", historyStore.Lines[0]);
        Assert.Contains("46800", historyStore.Lines[0]);
    }

    [Fact]
    public void ShowOrderHistory_AfterSuccessfulOrder_PrintsSavedEntry()
    {
        var processor = CreateProcessor(out var output, out _, out _);
        var request = SampleOrders.AssignmentSample();

        processor.ProcessOrder(request);
        processor.ShowOrderHistory();

        Assert.Contains("ORDER HISTORY", output.ToString());
        Assert.Contains("Rahul - ", output.ToString());
        Assert.Contains("46800", output.ToString());
    }

    private static OrderProcessor CreateProcessor(
        out StringWriter output,
        out InMemoryOrderHistoryStore historyStore,
        out RecordingEmailSender emailSender)
    {
        output = new StringWriter();
        historyStore = new InMemoryOrderHistoryStore();
        emailSender = new RecordingEmailSender(output);

        return new OrderProcessor(
            new OrderValidator(),
            new DiscountCalculator(),
            new ConsoleOrderPrinter(output),
            historyStore,
            emailSender);
    }
}

internal class InMemoryOrderHistoryStore : IOrderHistoryStore
{
    public List<string> Lines { get; } = [];

    public void Append(string orderId, string? customerName, string? email, decimal finalAmount)
    {
        Lines.Add(orderId + "," + customerName + "," + email + "," + finalAmount);
    }
}

internal class RecordingEmailSender : IConfirmationEmailSender
{
    private readonly TextWriter _output;

    public RecordingEmailSender(TextWriter output)
    {
        _output = output;
    }

    public void Send(string? email)
    {
        _output.WriteLine("Sending confirmation email to " + email);
        _output.WriteLine("Email sent successfully.");
    }
}
