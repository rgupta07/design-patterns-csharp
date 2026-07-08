# Abstract Factory Pattern

**Category:** Creational

## The one-line idea

Factory Method creates **one** product via an overridable method. Abstract Factory creates **a whole family of related products** that are meant to be used together — and guarantees they're compatible.

## What problem does it solve?

Suppose you're building a cross-platform UI toolkit. On Windows you need a `WindowsButton`, `WindowsCheckbox`, `WindowsScrollbar`. On macOS you need a `MacButton`, `MacCheckbox`, `MacScrollbar`. The rule you must never break: **don't mix families** — a `MacCheckbox` must never end up sitting next to a `WindowsButton` in the same window.

If you create widgets with scattered `new` calls and `if (os == Windows)` checks, two things go wrong:
1. The "which OS" decision is duplicated in dozens of places.
2. Nothing stops a bug where someone news up a `WindowsButton` but a `MacCheckbox` right next to it — the family constraint isn't enforced anywhere.

Abstract Factory solves this by bundling the creation of the *entire family* behind a single interface. You pick **one** concrete factory (`WindowsFactory` or `MacFactory`) at startup, and from then on every widget it hands you is guaranteed to belong to the same family. The rest of your code only ever talks to the abstract factory + abstract products, so it has no idea (and doesn't care) which OS it's running on.

## Intent (GoF definition)

> Provide an interface for creating families of related or dependent objects without specifying their concrete classes.

## Factory Method vs. Abstract Factory — the key distinction

| | Factory Method | Abstract Factory |
|---|---|---|
| Creates | **one** product | **a family** of related products |
| Mechanism | a single overridable method | an object (the factory) with **several** creation methods |
| You override | a method in a subclass | you implement a whole factory interface |
| Example | `CreateTransport()` → one `ITransport` | `WindowsFactory` → button + checkbox + scrollbar, all Windows |

A useful mental model: **an Abstract Factory is often implemented *using* several Factory Methods** — one creation method per product type, all grouped into one factory interface. So this isn't a competing pattern; it's the next step up in scope.

## The moving parts

1. **Abstract Products** — one interface per *kind* of product: `IButton`, `ICheckbox`.
2. **Concrete Products** — one implementation per (kind × family): `WindowsButton`, `MacButton`, `WindowsCheckbox`, `MacCheckbox`.
3. **Abstract Factory** — an interface declaring a creation method for *each* kind of product: `CreateButton()`, `CreateCheckbox()`.
4. **Concrete Factories** — one per family: `WindowsFactory` (makes Windows widgets), `MacFactory` (makes Mac widgets). Each returns only products of its own family.
5. **Client** — code that receives an `IUIFactory` and abstract products, and never names a concrete class.

## Bare-bones implementation

See [AbstractFactory.cs](AbstractFactory.cs). Sketch:

```csharp
// Abstract Products
public interface IButton   { string Paint(); }
public interface ICheckbox { string Paint(); }

// Concrete Products — Windows family
public class WindowsButton   : IButton   { public string Paint() => "Rendering a Windows button."; }
public class WindowsCheckbox : ICheckbox { public string Paint() => "Rendering a Windows checkbox."; }

// Concrete Products — Mac family
public class MacButton   : IButton   { public string Paint() => "Rendering a macOS button."; }
public class MacCheckbox : ICheckbox { public string Paint() => "Rendering a macOS checkbox."; }

// Abstract Factory — one creation method per product kind.
public interface IUIFactory
{
    IButton   CreateButton();
    ICheckbox CreateCheckbox();
}

// Concrete Factories — each produces ONE consistent family.
public class WindowsFactory : IUIFactory
{
    public IButton   CreateButton()   => new WindowsButton();
    public ICheckbox CreateCheckbox() => new WindowsCheckbox();
}

public class MacFactory : IUIFactory
{
    public IButton   CreateButton()   => new MacButton();
    public ICheckbox CreateCheckbox() => new MacCheckbox();
}
```

Client code — note it only ever sees `IUIFactory`, `IButton`, `ICheckbox`:

```csharp
public class Application
{
    private readonly IButton _button;
    private readonly ICheckbox _checkbox;

    public Application(IUIFactory factory)   // family chosen ONCE, injected in
    {
        _button   = factory.CreateButton();
        _checkbox = factory.CreateCheckbox();
    }

    public string Render() => $"{_button.Paint()} | {_checkbox.Paint()}";
}

// Somewhere at startup — the ONE place that knows the concrete family:
IUIFactory factory = isWindows ? new WindowsFactory() : new MacFactory();
var app = new Application(factory);
```

Because `factory` is the single source of widgets, it is **structurally impossible** to end up with a Windows button next to a Mac checkbox. That guarantee is the whole point.

## When to use it

- Your system needs to work with **multiple families** of related products, and products within a family must stay consistent (UI themes, cross-platform toolkits, database-provider suites like connection + command + reader, document formats with matching readers/writers).
- You want to swap an entire family at once by changing a single line (which concrete factory you instantiate).

## When NOT to reach for it

- If you only have one kind of product, you want **Factory Method**, not this.
- If your "families" never need to stay mutually consistent, this is overkill.
- Adding a brand-new *kind* of product (e.g. a new `ISlider`) is the pattern's weak spot: you must add a method to the factory interface and update *every* concrete factory. Abstract Factory is great at adding new *families*, awkward at adding new *product kinds*.

## Files in this folder

- [AbstractFactory.cs](AbstractFactory.cs) — bare-bones canonical reference (cross-platform UI widgets).
- [Example/Program.cs](Example/Program.cs) — runnable version of the UI-toolkit example, rendering both a Windows and a Mac "app" from the same client code.

## Next step

Read the example, run it, then open [Exercise/Problem.md](Exercise/Problem.md).
