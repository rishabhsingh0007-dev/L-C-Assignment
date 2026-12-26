using OrderManagement.History;
using OrderManagement.Models;
using OrderManagement.Notifications;
using OrderManagement.Pricing;
using OrderManagement.Printing;
using OrderManagement.Validation;

namespace OrderManagement.Processing;

public class OrderProcessor
{
    private readonly OrderValidator _validator;
    private readonly DiscountCalculator _discountCalculator;
    private readonly ConsoleOrderPrinter _printer;
    private readonly IOrderHistoryStore _historyStore;
    private readonly IConfirmationEmailSender _emailSender;
    private readonly List<string> _orderHistory = [];

    public OrderProcessor(
        OrderValidator validator,
        DiscountCalculator discountCalculator,
        ConsoleOrderPrinter printer,
        IOrderHistoryStore historyStore,
        IConfirmationEmailSender emailSender)
    {
        _validator = validator;
        _discountCalculator = discountCalculator;
        _printer = printer;
        _historyStore = historyStore;
        _emailSender = emailSender;
    }

    public decimal ProcessOrder(OrderRequest request)
    {
        _printer.PrintHeader();

        try
        {
            _validator.Validate(request);
        }
        catch (OrderValidationException exception)
        {
            _printer.PrintMessage(exception.Message);
            return 0;
        }

        return CompleteOrder(request);
    }

    public void ShowOrderHistory()
    {
        _printer.PrintOrderHistory(_orderHistory);
    }

    private decimal CompleteOrder(OrderRequest request)
    {
        var items = request.Items!;
        var subtotal = CalculateSubtotal(items);
        var discount = _discountCalculator.Calculate(subtotal, request.DiscountCode);
        var finalAmount = subtotal - discount;
        var orderId = Guid.NewGuid().ToString();

        _printer.PrintPaymentSelected(request.PaymentMethod);
        PrintReceiptItems(request, items);
        ReduceStockIfRequested(request, items);
        _printer.PrintTotals(subtotal, discount, finalAmount, orderId);
        RecordOrder(orderId, request, finalAmount);
        SendEmailIfRequested(request);
        _printer.PrintSuccess();

        return finalAmount;
    }

    private static decimal CalculateSubtotal(List<OrderItem> items)
    {
        decimal subtotal = 0;

        foreach (var item in items)
        {
            subtotal += item.LineTotal;
        }

        return subtotal;
    }

    private void PrintReceiptItems(OrderRequest request, List<OrderItem> items)
    {
        _printer.PrintCustomerDetails(request);

        foreach (var item in items)
        {
            _printer.PrintItem(item);
        }
    }

    private static void ReduceStockIfRequested(OrderRequest request, List<OrderItem> items)
    {
        if (!request.UpdateInventory)
        {
            return;
        }

        foreach (var item in items)
        {
            item.ReduceStock();
        }
    }

    private void RecordOrder(string orderId, OrderRequest request, decimal finalAmount)
    {
        _orderHistory.Add(orderId + " - " + request.CustomerName + " - " + finalAmount);
        _historyStore.Append(orderId, request.CustomerName, request.Email, finalAmount);
    }

    private void SendEmailIfRequested(OrderRequest request)
    {
        if (request.SendConfirmationEmail)
        {
            _emailSender.Send(request.Email);
        }
    }
}
