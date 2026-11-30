using RefactoringLab;

var shipping = new ShippingCostCalculator(new IShippingCarrier[]
{
    new AramexCarrier(),
    new FedExCarrier(),
    new DhlCarrier(),
    new BostaCarrier()
});

Console.WriteLine($"Aramex 2kg -> {shipping.Calculate("Aramex", 2)}");
Console.WriteLine($"FedEx 2kg  -> {shipping.Calculate("FedEx", 2)}");
Console.WriteLine($"Bosta 2kg  -> {shipping.Calculate("Bosta", 2)}");
Console.WriteLine();

var processor = new OrderProcessor(new SqlOrderRepository(), new SmtpEmailSender());
processor.Process(1001, "customer@example.com");
Console.WriteLine();

var scheduledTime = DateTime.Today.AddHours(18);

new Notification(new EmailChannel(), isUrgent: true, sendAt: scheduledTime)
    .Send("customer@example.com", "Your order ships tomorrow");
new Notification(new SmsChannel(), isUrgent: true)
    .Send("+201000000000", "OTP 4821");
new Notification(new PushNotificationChannel(), isUrgent: true, sendAt: scheduledTime)
    .Send("device-token-91", "Flash sale starts soon");
new Notification(new PushNotificationChannel(), sendAt: scheduledTime)
    .Send("device-token-91", "Weekly digest ready");
new Notification(new SmsChannel(), isUrgent: true, sendAt: scheduledTime)
    .Send("+201000000000", "Payment reminder");
