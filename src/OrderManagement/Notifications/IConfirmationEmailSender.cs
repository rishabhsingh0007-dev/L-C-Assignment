namespace OrderManagement.Notifications;

public interface IConfirmationEmailSender
{
    void Send(string? email);
}
