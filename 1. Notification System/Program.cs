using System;


public interface INotificationService
{
    void SendNotification(string recipient, string message);
}


public class EmailNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Sending Email to {recipient}: {message}");
    }
}


public class SmsNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Sending SMS to {recipient}: {message}");
    }
}


public class PushNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Sending Push Notification to {recipient}: {message}");
    }
}


class Program
{
    static void Main()
    {
        INotificationService email = new EmailNotificationService();
        INotificationService sms = new SmsNotificationService();
        INotificationService push = new PushNotificationService();

        email.SendNotification("user@example.com", "Hello via Email!");
        sms.SendNotification("0123456789", "Hello via SMS!");
        push.SendNotification("User123", "Hello via Push!");
    }
}