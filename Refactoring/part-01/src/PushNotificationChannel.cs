namespace RefactoringLab;

public class PushNotificationChannel : INotificationChannel
{
    public void Deliver(string to, string message, DateTime? sendAt = null)
    {
        var tag = sendAt.HasValue ? $"push scheduled {sendAt.Value:g}" : "push";
        Console.WriteLine($"[{tag}] {to}: {message}");
    }
}
