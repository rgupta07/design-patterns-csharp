// Abstract Factory Pattern — bare-bones reference implementation.
//
// The pattern in its purest form (compare with Example/Program.cs). Keep
// this as the file you glance at to recall the raw shape: an abstract
// factory with ONE creation method per product KIND, and concrete
// factories that each produce ONE consistent FAMILY of products.
//
// Not a project on its own — a reference snippet. Copy into a console
// project (uncomment the demo at the bottom) to run it.

// --- Abstract Products: one interface per KIND of product. ---
public interface IButton   { string Paint(); }
public interface ICheckbox { string Paint(); }

// --- Concrete Products: Windows family. ---
public class WindowsButton   : IButton   { public string Paint() => "Rendering a Windows button."; }
public class WindowsCheckbox : ICheckbox { public string Paint() => "Rendering a Windows checkbox."; }

// --- Concrete Products: macOS family. ---
public class MacButton   : IButton   { public string Paint() => "Rendering a macOS button."; }
public class MacCheckbox : ICheckbox { public string Paint() => "Rendering a macOS checkbox."; }

// --- Abstract Factory: one creation method per product KIND. ---
public interface IUIFactory
{
    IButton   CreateButton();
    ICheckbox CreateCheckbox();
}

// --- Concrete Factories: each produces ONE consistent family. ---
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

// --- Client: depends ONLY on the abstractions. It cannot mix families
//     because every widget comes from the single injected factory. ---
public class Application
{
    private readonly IButton _button;
    private readonly ICheckbox _checkbox;

    public Application(IUIFactory factory)
    {
        _button   = factory.CreateButton();
        _checkbox = factory.CreateCheckbox();
    }

    public string Render() => $"{_button.Paint()} | {_checkbox.Paint()}";
}

/*
=== Demo ===

class Program
{
    static void Main()
    {
        // The ONE place that knows a concrete family. Swap this line and
        // the entire app switches families — client code is untouched.
        foreach (var os in new[] { "Windows", "Mac" })
        {
            IUIFactory factory = os == "Windows"
                ? new WindowsFactory()
                : new MacFactory();

            var app = new Application(factory);
            Console.WriteLine($"{os}: {app.Render()}");
        }
    }
}
*/
