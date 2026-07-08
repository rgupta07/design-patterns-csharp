# Factory Method Pattern

**Category:** Creational

## What problem does it solve?

Imagine you have code that needs to create objects, but you don't want that code to be hard-wired to specific concrete classes. The classic pain point:

```csharp
// Rigid: this method is glued to the concrete `TruckDelivery` class.
public void PlanDelivery()
{
    var transport = new TruckDelivery();   // <-- hard-coded
    transport.Deliver();
}
```

The moment you need to also support ships, drones, or bikes, you're back editing this method and sprinkling `if/else` or `switch` statements over concrete types everywhere the object gets created. Every new type means touching existing, working code (violating the **Open/Closed Principle** — code should be open to extension, closed to modification).

Factory Method fixes this by **moving the `new` out of the business logic and into a dedicated overridable method**. The business logic calls that method and works purely against an *abstraction* (interface/base class), never naming a concrete type. Subclasses decide which concrete type to actually instantiate.

## Intent (GoF definition)

> Define an interface for creating an object, but let subclasses decide which class to instantiate. Factory Method lets a class defer instantiation to subclasses.

## The moving parts

1. **Product** — an interface (or abstract class) describing what the created objects can do. e.g. `ITransport` with a `Deliver()` method.
2. **Concrete Products** — the actual implementations. e.g. `Truck`, `Ship`.
3. **Creator** — an abstract class that declares the **factory method** (e.g. `CreateTransport()`) returning a `Product`. Crucially, it *also* contains the real business logic (`PlanDelivery()`) that *uses* the product — and that logic calls the factory method instead of `new`.
4. **Concrete Creators** — subclasses that override the factory method to return a specific concrete product. e.g. `RoadLogistics` returns a `Truck`; `SeaLogistics` returns a `Ship`.

The key insight: the Creator's business logic doesn't know *or care* which concrete product it gets. Add a new product type by adding a new Product class + a new Creator subclass — **without touching any existing code**.

## Bare-bones implementation

See [FactoryMethod.cs](FactoryMethod.cs) for the canonical reference form. In short:

```csharp
// Product
public interface ITransport
{
    string Deliver();
}

// Concrete Products
public class Truck : ITransport
{
    public string Deliver() => "Delivering by land in a box.";
}

public class Ship : ITransport
{
    public string Deliver() => "Delivering by sea in a container.";
}

// Creator — declares the factory method AND uses it in real logic.
public abstract class Logistics
{
    // The factory method. Subclasses fill in the "which class" decision.
    public abstract ITransport CreateTransport();

    // Business logic that depends only on the ITransport abstraction.
    public string PlanDelivery()
    {
        ITransport transport = CreateTransport();   // no `new`, no concrete type
        return $"Logistics: {transport.Deliver()}";
    }
}

// Concrete Creators
public class RoadLogistics : Logistics
{
    public override ITransport CreateTransport() => new Truck();
}

public class SeaLogistics : Logistics
{
    public override ITransport CreateTransport() => new Ship();
}
```

Usage:

```csharp
Logistics logistics = new RoadLogistics();   // pick the creator once
Console.WriteLine(logistics.PlanDelivery());  // -> "Logistics: Delivering by land in a box."
```

## Factory Method vs. "Simple Factory" (an important clarification)

People often call *any* method that returns objects a "factory," including a single static method with a `switch`:

```csharp
// This is a "Simple Factory" — NOT the GoF Factory Method pattern.
public static ITransport Create(string type) => type switch
{
    "road" => new Truck(),
    "sea"  => new Ship(),
    _      => throw new ArgumentException()
};
```

That's a useful, common idiom — but it's not the *pattern*. The GoF Factory Method specifically uses **inheritance and an overridable method**: the decision of which class to create is expressed by *which subclass you're using*, not by a runtime string/enum inside a `switch`. The pattern's payoff is that adding a new product needs a new subclass, not an edit to an existing `switch`. Know both; know that they're different.

## When to use it

- You don't know ahead of time the exact types your code must work with, or you want to let others extend your framework with their own types.
- You want to localize the "which concrete class" knowledge in one overridable spot instead of scattering `new ConcreteType()` across a codebase.
- You have parallel class hierarchies and each "creator" naturally pairs with a "product."

## When NOT to reach for it

- If you only ever have one product type and no realistic prospect of more, the abstract-class-plus-subclass ceremony is overkill — just `new` the thing.
- If a simple factory method or a DI container already gives you the flexibility you need, prefer that; it's less machinery.

## Files in this folder

- [FactoryMethod.cs](FactoryMethod.cs) — bare-bones canonical reference (transport/logistics).
- [Example/Program.cs](Example/Program.cs) — a runnable notification-sender example: the same business logic (`Notify()`) produces email vs. SMS notifications purely by which creator subclass is used.

## Next step

Read the example, run it, then open [Exercise/Problem.md](Exercise/Problem.md).
