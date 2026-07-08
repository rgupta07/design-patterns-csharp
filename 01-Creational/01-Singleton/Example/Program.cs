// Singleton Pattern — demo
// A Logger that the whole "application" shares. No matter where you ask for
// Logger.Instance, you get back the exact same object with the exact same
// in-memory history.

var orderService = new OrderService();
var paymentService = new PaymentService();

orderService.PlaceOrder("Order#1001");
paymentService.ProcessPayment("Order#1001", 49.99m);
orderService.PlaceOrder("Order#1002");

// Proof: both services were writing to the SAME Logger instance.
Console.WriteLine();
Console.WriteLine("=== Full log history (read back from the singleton) ===");
foreach (var entry in Logger.Instance.History)
{
    Console.WriteLine(entry);
}

Console.WriteLine();
Console.WriteLine($"Are the two references the same object? " +
    $"{ReferenceEquals(Logger.Instance, Logger.Instance)}");


public sealed class Logger
{
    private static readonly Lazy<Logger> _instance =
        new Lazy<Logger>(() => new Logger());

    public static Logger Instance => _instance.Value;

    private readonly List<string> _history = new();
    public IReadOnlyList<string> History => _history;

    // Private constructor: nobody outside this class can call `new Logger()`.
    private Logger()
    {
        Console.WriteLine("[Logger] Instance created for the first time.");
    }

    public void Log(string message)
    {
        var entry = $"{DateTime.Now:HH:mm:ss} - {message}";
        _history.Add(entry);
        Console.WriteLine($"[Logger] {entry}");
    }
}

public class OrderService
{
    public void PlaceOrder(string orderId)
    {
        Logger.Instance.Log($"Order placed: {orderId}");
    }
}

public class PaymentService
{
    public void ProcessPayment(string orderId, decimal amount)
    {
        Logger.Instance.Log($"Payment of {amount:C} processed for {orderId}");
    }
}
