// Factory Method Pattern — bare-bones reference implementation.
//
// The pattern in its purest form (no realistic business scenario, compare
// with Example/Program.cs). Keep this as the file you glance at to recall
// the raw shape: a Creator that declares an overridable factory method and
// uses it inside real logic, and Concrete Creators that each decide which
// Concrete Product to return.
//
// Not a project on its own — a reference snippet. Copy into a console
// project (uncomment the demo at the bottom) to run it.

// --- Product: what all created objects can do. ---
public interface ITransport
{
    string Deliver();
}

// --- Concrete Products. ---
public class Truck : ITransport
{
    public string Deliver() => "Delivering by land in a box.";
}

public class Ship : ITransport
{
    public string Deliver() => "Delivering by sea in a container.";
}

// --- Creator: declares the factory method AND contains the business
//     logic that consumes the product. Note PlanDelivery() never names
//     a concrete transport type. ---
public abstract class Logistics
{
    // The "factory method". Subclasses decide the concrete class.
    public abstract ITransport CreateTransport();

    // Business logic depends only on the ITransport abstraction.
    public string PlanDelivery()
    {
        ITransport transport = CreateTransport();
        return $"Logistics: {transport.Deliver()}";
    }
}

// --- Concrete Creators: each overrides the factory method. ---
public class RoadLogistics : Logistics
{
    public override ITransport CreateTransport() => new Truck();
}

public class SeaLogistics : Logistics
{
    public override ITransport CreateTransport() => new Ship();
}

/*
=== Demo ===

class Program
{
    static void Main()
    {
        // Adding a new transport type (e.g. AirLogistics + Plane) requires
        // NO changes to Logistics or to this calling code — just two new
        // classes. That's the Open/Closed payoff.
        Logistics[] logistics = { new RoadLogistics(), new SeaLogistics() };

        foreach (var l in logistics)
        {
            Console.WriteLine(l.PlanDelivery());
        }
    }
}
*/
