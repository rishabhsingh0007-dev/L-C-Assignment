namespace OrderManagement.History;

public class FileOrderHistoryStore : IOrderHistoryStore
{
    private readonly string _filePath;

    public FileOrderHistoryStore(string filePath)
    {
        _filePath = filePath;
    }

    public void Append(string orderId, string? customerName, string? email, decimal finalAmount)
    {
        var line = orderId + "," + customerName + "," + email + "," + finalAmount;
        File.AppendAllText(_filePath, line + Environment.NewLine);
    }
}
