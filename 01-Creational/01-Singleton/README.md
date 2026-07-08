# Singleton Pattern

**Category:** Creational

## What problem does it solve?

Sometimes you need exactly **one** instance of a class to exist for the entire lifetime of an application — and you need a single, well-known point of access to it. Examples: a logger, an app-wide configuration object, a connection pool manager, a cache.

If any code can just `new SomeClass()` whenever it wants, you can end up with:
- Multiple independent instances that get out of sync (e.g., two loggers writing to two different files).
- Wasted resources (re-reading a config file, re-opening a connection pool, every time).
- No central coordination point.

Singleton solves this by making the class itself responsible for controlling its own instantiation, and guaranteeing there's only ever one instance.

## Intent (GoF definition)

> Ensure a class has only one instance, and provide a global point of access to it.

## Key ingredients

1. A **private constructor** — so no outside code can call `new`.
2. A **static field** holding the one-and-only instance.
3. A **static property/method** that returns that instance, creating it on first access ("lazy initialization") if it doesn't exist yet.

## Basic implementation (not thread-safe — for illustration only)

```csharp
public sealed class Configuration
{
    private static Configuration? _instance;

    private Configuration()
    {
        // Expensive setup goes here (e.g., reading a file)
    }

    public static Configuration Instance => _instance ??= new Configuration();

    public string AppName { get; set; } = "MyApp";
}
```

This works fine in single-threaded code, but if two threads call `Instance` at the exact same time, they could both see `_instance == null` and both construct an object — breaking the "only one instance" guarantee.

## Thread-safe implementation using `Lazy<T>` (the modern, idiomatic C# way)

```csharp
public sealed class Configuration
{
    private static readonly Lazy<Configuration> _instance =
        new Lazy<Configuration>(() => new Configuration());

    private Configuration()
    {
        // Expensive setup goes here
    }

    public static Configuration Instance => _instance.Value;

    public string AppName { get; set; } = "MyApp";
}
```

`Lazy<T>` handles the double-checked locking internally (by default, `Lazy<T>` is thread-safe: `LazyThreadSafetyMode.ExecutionAndPublication`), so you get thread-safety and lazy loading for free without writing any lock code yourself. **This is the version you should reach for in real C# code.**

## Things to watch out for

- **`sealed`**: mark the class `sealed` so nobody can subclass it and break the single-instance guarantee.
- **Testability**: Singletons are notorious for making unit testing harder (global mutable state, hard to swap out for a mock). In real projects, prefer registering a class as a singleton *lifetime* in a Dependency Injection container (e.g., `services.AddSingleton<IConfiguration, Configuration>()`) rather than hand-rolling the static-instance pattern. You still get "one instance for the app," but you keep the ability to inject an interface and substitute a fake in tests. The hand-rolled version is what you're learning here because it's the classic GoF form and helps you recognize the *pattern* wherever it shows up (including inside DI containers themselves).
- **Overuse**: Singleton is one of the most overused/misused patterns — it's essentially glorified global state. Use it when there is a genuine architectural reason only one instance should exist (e.g., a hardware resource, a single log file handle), not just as a convenient way to avoid passing objects around.

## Files in this folder

- [Singleton.cs](Singleton.cs) — the bare-bones, canonical reference implementation (double-checked locking version, matching the classic GoF-style form you'll see on most pattern reference sites). This is the one to glance at when you just want to recall the raw shape of the pattern.
- [Example/Program.cs](Example/Program.cs) — the same idea applied to a more realistic scenario: a `Logger` singleton (using the `Lazy<T>` variant) that multiple parts of a fake application write to, proving they all share the same instance.

Both are valid ways to write a thread-safe Singleton in C# — `Lazy<T>` is generally preferred in real code because it's less error-prone than hand-rolled double-checked locking, but you should recognize both forms.

## Next step

Once you've read the example and run it, head to [Exercise/Problem.md](Exercise/Problem.md) for a problem to solve on your own.
