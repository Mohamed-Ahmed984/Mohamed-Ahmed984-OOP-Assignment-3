using RefactoringLab;

var shipping = new ShippingCostCalculator();
Console.WriteLine($"Aramex 2kg → {shipping.Calculate(new Aramex(), 2)}");
Console.WriteLine($"FedEx 2kg  → {shipping.Calculate(new FedEx(), 2)}");
Console.WriteLine();

var processor = new OrderProcessor(new SqlOrderRepository(), new SmtpEmailSender());
processor.Process(1001, "customer@example.com");
Console.WriteLine();

var evening = DateTime.Today.AddHours(18);
new Notification(new EmailChannel()).Send("customer@example.com", "Your order ships tomorrow", true, evening);
new Notification(new SmsChannel()).Send("+201000000000", "OTP 4821", urgent: true);

Console.WriteLine($"UPS 2kg → {shipping.Calculate(new UPS(), 2)}");
new Notification(new PushChannel()).Send("customer", "Order shipped", sendAt: evening);
