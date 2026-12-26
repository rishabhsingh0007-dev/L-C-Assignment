namespace OrderManagement.Notifications;

public class ConsoleConfirmationEmailSender : IConfirmationEmailSender
{
    private readonly TextWriter _output;

    public ConsoleConfirmationEmailSender(TextWriter output)
    {
        _output = output;
    }

    public void Send(string? email)
    {
        _output.WriteLine("Sending confirmation email to " + email);
        _output.WriteLine("Email sent successfully.");
    }
}
