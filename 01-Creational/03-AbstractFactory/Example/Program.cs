// Abstract Factory Pattern — demo
//
// Scenario: a cross-platform desktop app. Each OS needs its own family of
// widgets (button + checkbox), and widgets must never be mixed across
// families. The Application (client) is written ONCE against the abstract
// factory + abstract products; the concrete family is chosen in a single
// place at startup.

foreach (var os in new[] { "Windows", "Mac" })
{
    // The ONE line that knows a concrete family. Everything downstream is
    // family-agnostic, so it's impossible to render a Mac checkbox next to
    // a Windows button.
    IUIFactory factory = os == "Windows"
        ? new WindowsFactory()
        : new MacFactory();

    var app = new Application(factory);
    Console.WriteLine($"{os,-8}: {app.Render()}");
}


// --- Abstract Products ---
public interface IButton   { string Paint(); }
public interface ICheckbox { string Paint(); }

// --- Concrete Products: Windows family ---
public class WindowsButton   : IButton   { public string Paint() => "[ Windows Button ]"; }
public class WindowsCheckbox : ICheckbox { public string Paint() => "[x] Windows Checkbox"; }

// --- Concrete Products: macOS family ---
public class MacButton   : IButton   { public string Paint() => "( macOS Button )"; }
public class MacCheckbox : ICheckbox { public string Paint() => "[✓] macOS Checkbox"; }

// --- Abstract Factory ---
public interface IUIFactory
{
    IButton   CreateButton();
    ICheckbox CreateCheckbox();
}

// --- Concrete Factories: each yields one consistent family ---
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

// --- Client: never names a concrete product or factory ---
public class Application
{
    private readonly IButton _button;
    private readonly ICheckbox _checkbox;

    public Application(IUIFactory factory)
    {
        _button   = factory.CreateButton();
        _checkbox = factory.CreateCheckbox();
    }

    public string Render() => $"{_button.Paint()}  |  {_checkbox.Paint()}";
}
