// Factory Method Pattern — demo
//
// Scenario: an app needs to send notifications. The *logic* around sending
// (send, then log the result) is the same regardless of channel — only the
// concrete notification differs (email vs. SMS vs. push...). We put the
// shared logic in the Creator (NotificationService.Notify) and let each
// subclass decide which concrete Notification to build.

var services = new NotificationService[]
{
    new EmailNotificationService(),
    new SmsNotificationService(),
};

foreach (var service in services)
{
    Console.WriteLine(service.Notify("Your order #1001 has shipped."));
}

// Adding a "PushNotificationService" later means adding two classes
// (a PushNotification product + a PushNotificationService creator) and
// nothing in the code above or in the base class needs to change.


// --- Product ---
public interface INotification
{
    string Channel { get; }
    string Send(string message);
}

// --- Concrete Products ---
public class EmailNotification : INotification
{
    public string Channel => "Email";
    public string Send(string message) => $"[Email] Composing MIME message and sending: \"{message}\"";
}

public class SmsNotification : INotification
{
    public string Channel => "SMS";
    public string Send(string message) => $"[SMS] Sending 160-char text: \"{message}\"";
}

// --- Creator: holds the shared workflow, defers the "which channel" choice ---
public abstract class NotificationService
{
    // Factory method — the one thing subclasses must supply.
    protected abstract INotification CreateNotification();

    // Shared business logic, written entirely against INotification.
    public string Notify(string message)
    {
        INotification notification = CreateNotification();
        var result = notification.Send(message);
        return $"{result}\n   -> logged delivery via {notification.Channel} channel.";
    }
}

// --- Concrete Creators ---
public class EmailNotificationService : NotificationService
{
    protected override INotification CreateNotification() => new EmailNotification();
}

public class SmsNotificationService : NotificationService
{
    protected override INotification CreateNotification() => new SmsNotification();
}
