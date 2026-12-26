using OrderManagement.History;
using OrderManagement.Models;
using OrderManagement.Notifications;
using OrderManagement.Pricing;
using OrderManagement.Printing;
using OrderManagement.Processing;
using OrderManagement.Validation;

namespace OrderManagement;

internal class Program
{
    private const string OrderHistoryFilePath = "order-history.txt";

    private static void Main()
    {
        var printer = new ConsoleOrderPrinter(Console.Out);
        var processor = CreateOrderProcessor(printer);

        var total = processor.ProcessOrder(CreateSampleOrder());

        printer.PrintReturnedTotal(total);
        processor.ShowOrderHistory();

        Console.ReadLine();
    }

    private static OrderProcessor CreateOrderProcessor(ConsoleOrderPrinter printer)
    {
        return new OrderProcessor(
            new OrderValidator(),
            new DiscountCalculator(),
            printer,
            new FileOrderHistoryStore(OrderHistoryFilePath),
            new ConsoleConfirmationEmailSender(Console.Out));
    }

    private static OrderRequest CreateSampleOrder()
    {
        return new OrderRequest
        {
            Items =
            [
                new OrderItem
                {
                    ProductName = "Laptop",
                    Price = 50000,
                    Quantity = 1,
                    AvailableStock = 5
                },
                new OrderItem
                {
                    ProductName = "Mouse",
                    Price = 1000,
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
