namespace RefactoringLab;

public interface IChannel
{
    string Name { get; }
}

public class EmailChannel : IChannel
{
    public string Name => "email";
}

public class SmsChannel : IChannel
{
    public string Name => "sms";
}

public class Notification(IChannel channel)
{
    public void Send(string to, string message, bool urgent = false, DateTime? sendAt = null)
    {
        var schedule = sendAt.HasValue ? $" scheduled {sendAt:g}" : "";
        var prefix = urgent ? "[URGENT] " : "";
        Console.WriteLine($"[{channel.Name}{schedule}] {to}: {prefix}{message}");
    }
}
