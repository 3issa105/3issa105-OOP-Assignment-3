namespace RefactoringLab;

public interface INotificationChannel
{
    void Deliver(string to, string message, DateTime? sendAt = null);
}

public class EmailChannel : INotificationChannel
{
    public void Deliver(string to, string message, DateTime? sendAt = null)
    {
        var tag = sendAt.HasValue ? $"email scheduled {sendAt.Value:g}" : "email";
        Console.WriteLine($"[{tag}] {to}: {message}");
    }
}

public class SmsChannel : INotificationChannel
{
    public void Deliver(string to, string message, DateTime? sendAt = null)
    {
        var tag = sendAt.HasValue ? $"sms scheduled {sendAt.Value:g}" : "sms";
        Console.WriteLine($"[{tag}] {to}: {message}");
    }
}

public class Notification
{
    private readonly INotificationChannel _channel;
    private readonly bool _isUrgent;
    private readonly DateTime? _sendAt;

    public Notification(INotificationChannel channel, bool isUrgent = false, DateTime? sendAt = null)
    {
        _channel = channel;
        _isUrgent = isUrgent;
        _sendAt = sendAt;
    }

    public void Send(string to, string message)
    {
        var body = _isUrgent ? $"[URGENT] {message}" : message;
        _channel.Deliver(to, body, _sendAt);
    }
}
