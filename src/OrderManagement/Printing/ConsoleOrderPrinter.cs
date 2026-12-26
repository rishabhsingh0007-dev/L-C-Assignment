using OrderManagement.Models;

namespace OrderManagement.Printing;

public class ConsoleOrderPrinter
{
    private const string SectionBorder = "================================";
    private const string Divider = "--------------------------------";
    private readonly TextWriter _output;

    public ConsoleOrderPrinter(TextWriter output)
    {
        _output = output;
    }

    public void PrintHeader()
    {
        _output.WriteLine(SectionBorder);
        _output.WriteLine("       ORDER PROCESSING");
        _output.WriteLine(SectionBorder);
    }

    public void PrintMessage(string message)
    {
        _output.WriteLine(message);
    }

    public void PrintPaymentSelected(string? paymentMethod)
    {
        _output.WriteLine(paymentMethod + " payment selected.");
    }

    public void PrintCustomerDetails(OrderRequest request)
    {
        _output.WriteLine(Divider);
        _output.WriteLine("Customer: " + request.CustomerName);
        _output.WriteLine("Email: " + request.Email);
        _output.WriteLine("Address: " + request.Address);
        _output.WriteLine("Payment: " + request.PaymentMethod);
        _output.WriteLine(Divider);
    }

    public void PrintItem(OrderItem item)
    {
        _output.WriteLine(
            item.ProductName + " | " +
            item.Quantity + " | " +
            item.Price + " | " +
            item.LineTotal);
    }

    public void PrintTotals(decimal subtotal, decimal discount, decimal finalAmount, string orderId)
    {
        _output.WriteLine(Divider);
        _output.WriteLine("Subtotal: " + subtotal);
        _output.WriteLine("Discount: " + discount);
        _output.WriteLine("Final Amount: " + finalAmount);
        _output.WriteLine("Order ID: " + orderId);
    }

    public void PrintSuccess()
    {
        _output.WriteLine("Order processed successfully.");
        _output.WriteLine(SectionBorder);
    }

    public void PrintReturnedTotal(decimal total)
    {
        _output.WriteLine("Returned Total: " + total);
    }

    public void PrintOrderHistory(IEnumerable<string> orderHistory)
    {
        _output.WriteLine("ORDER HISTORY");

        foreach (var order in orderHistory)
        {
            _output.WriteLine(order);
        }
    }
}
