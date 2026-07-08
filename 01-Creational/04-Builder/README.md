# Builder Pattern

**Category:** Creational

## What problem does it solve?

Some objects need a lot of setup to construct. Think of building an HTTP request (URL, method, headers, query params, body, timeout, retries...), a database connection string, a complex domain object like a `Pizza` or a `House`. Most of those inputs are optional and have sensible defaults.

The naive approaches both hurt:

**1. The telescoping constructor** — one constructor per combination of parameters:
```csharp
public Pizza(int size) { ... }
public Pizza(int size, bool cheese) { ... }
public Pizza(int size, bool cheese, bool pepperoni) { ... }
public Pizza(int size, bool cheese, bool pepperoni, bool mushrooms) { ... }
// ...and it keeps growing. Callers write `new Pizza(12, true, false, true, false, true)`
// — what does the 4th argument mean? Nobody knows without checking the signature.
```
This explodes combinatorially and the call sites are unreadable (a row of `true, false, true` booleans).

**2. One giant constructor + setters** — construct empty, then set everything:
```csharp
var pizza = new Pizza();
pizza.Size = 12;
pizza.Cheese = true;
// ...
```
Now the object is **mutable** and can exist in a half-built, invalid state (what if someone forgets to set `Size`?). You lose the ability to make it immutable.

**Builder** solves this: move the step-by-step construction into a separate **builder** object. You call readable, named steps in any order, then call one final `Build()` that produces the finished (often immutable) product — validated, all at once.

## Intent (GoF definition)

> Separate the construction of a complex object from its representation, so that the same construction process can create different representations.

## Two flavors you'll see in C#

There's the **full GoF Builder** (with a `Director` and an abstract builder interface, used when you genuinely need multiple *representations* of the product), and the **fluent builder** (the common, pragmatic C# form — method chaining, no director). We'll cover both, but the fluent builder is what you'll write 95% of the time.

### Flavor 1 — Fluent builder (the everyday C# form)

Each configuration method returns `this`, so calls chain. A final `Build()` returns the product.

```csharp
public class Pizza   // the Product — immutable once built
{
    public int Size { get; }
    public bool Cheese { get; }
    public IReadOnlyList<string> Toppings { get; }

    // Constructor is internal to the build process; callers go through the builder.
    internal Pizza(int size, bool cheese, IReadOnlyList<string> toppings)
    {
        Size = size;
        Cheese = cheese;
        Toppings = toppings;
    }

    public override string ToString() =>
        $"{Size}\" pizza | cheese: {Cheese} | toppings: {string.Join(", ", Toppings)}";
}

public class PizzaBuilder
{
    private int _size = 12;              // sensible defaults
    private bool _cheese = true;
    private readonly List<string> _toppings = new();

    public PizzaBuilder Size(int inches)        { _size = inches; return this; }
    public PizzaBuilder Cheese(bool on)         { _cheese = on; return this; }
    public PizzaBuilder AddTopping(string name) { _toppings.Add(name); return this; }

    public Pizza Build()
    {
        if (_size <= 0) throw new InvalidOperationException("Size must be positive.");
        return new Pizza(_size, _cheese, _toppings);   // validate + construct in one shot
    }
}
```

Usage — readable, order-independent, no boolean soup:
```csharp
var pizza = new PizzaBuilder()
    .Size(14)
    .AddTopping("pepperoni")
    .AddTopping("mushrooms")
    .Build();
```

### Flavor 2 — Classic GoF Builder (with Director)

Used when you want to encode reusable *construction recipes*. The **Director** knows the sequence of steps to build a particular representation; the **Builder** knows how to perform each step. Same director can drive different builders to produce different products.

```csharp
public interface IReportBuilder
{
    void AddHeader(string title);
    void AddRow(string data);
    void AddFooter(string note);
    string GetResult();
}

// The Director encapsulates a construction RECIPE, reusable across builders.
public class ReportDirector
{
    public void BuildStandardReport(IReportBuilder builder, string title)
    {
        builder.AddHeader(title);
        builder.AddRow("...data...");
        builder.AddFooter("Generated automatically");
    }
}
```
Swap in an `HtmlReportBuilder` vs a `PlainTextReportBuilder` and the *same* director recipe produces two different representations. That "same process, different representation" is the GoF intent's emphasis — and the reason the Director exists.

**In practice:** most C# code skips the Director and just uses the fluent builder. Reach for the Director only when the *construction sequence* itself is worth naming and reusing.

## When to use it

- An object has many optional parameters / configuration knobs.
- You want the finished object to be **immutable** but still convenient to configure.
- You want to prevent objects from existing in a half-built, invalid state — validation happens once in `Build()`.
- (GoF/Director case) You need the same construction steps to yield different representations.

## When NOT to reach for it

- The object has 1–3 simple parameters — just use a constructor. A builder is ceremony you don't need.
- In modern C#, for plain data holders, **object initializers** (`new Pizza { Size = 14 }`) or **`record` types with `init` setters** and `required` members cover many cases with zero builder code. Reach for a hand-written builder when you need validation, computed steps, additive collections (like `AddTopping`), or a Director recipe — not just to set a few properties.

## Files in this folder

- [Builder.cs](Builder.cs) — bare-bones canonical reference, showing **both** the fluent builder and the classic Director-based form.
- [Example/Program.cs](Example/Program.cs) — a runnable fluent `HttpRequestBuilder`.

## Next step

Read the example, run it, then open [Exercise/Problem.md](Exercise/Problem.md).
