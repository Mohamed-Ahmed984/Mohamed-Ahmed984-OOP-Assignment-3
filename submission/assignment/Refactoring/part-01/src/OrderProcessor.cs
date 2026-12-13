namespace RefactoringLab;

public interface IOrderRepository
{
    void Save(int orderId, DateTime processedAt);
}

public interface IEmailSender
{
    void Send(string to, string body);
}

public class OrderProcessor(IOrderRepository repo, IEmailSender email)
{
    public void Process(int orderId, string customerEmail)
    {
        var now = DateTime.Now;
        repo.Save(orderId, now);
        email.Send(customerEmail, $"Order {orderId} confirmed at {now}");
    }
}
public class SqlOrderRepository : IOrderRepository
{
    public void Save(int orderId, DateTime processedAt) =>
        Console.WriteLine($"[SQL] save order {orderId} @ {processedAt:O}");
}

public class SmtpEmailSender : IEmailSender
{
    public void Send(string to, string body) =>
        Console.WriteLine($"[SMTP] to={to} body={body}");
}
