namespace OrderManagement.History;

public interface IOrderHistoryStore
{
    void Append(string orderId, string? customerName, string? email, decimal finalAmount);
}
