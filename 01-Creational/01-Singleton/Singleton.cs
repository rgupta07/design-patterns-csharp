// Singleton Pattern — bare-bones reference implementation.
//
// This is the pattern in its purest form, stripped of any "real" business
// scenario (compare with Example/Program.cs, which wraps the same idea
// around a Logger used by multiple services). Keep this file as the one
// you glance at to recall the raw shape of the pattern.
//
// Not part of a project on its own — it's a reference snippet, copy the
// class into wherever you need a Singleton, or drop it into a console
// project to run the demo at the bottom.

using System.Threading;

public class Singleton
{
    // The one and only instance. Starts out null, created on first request.
    private static Singleton? _instance;

    // Guards against two threads creating two instances at the same time.
    private static readonly object _lock = new object();

    // Private constructor: only this class can call `new Singleton()`.
    private Singleton(string value)
    {
        Value = value;
    }

    // Some state the instance carries, just to make it observable in the demo.
    public string Value { get; }

    // Classic "double-checked locking":
    //   1st check (no lock)  -> fast path once the instance already exists.
    //   lock                 -> only one thread at a time gets past this point.
    //   2nd check (in lock)  -> in case two threads both entered the lock queue
    //                           before the instance existed.
    public static Singleton GetInstance(string value)
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new Singleton(value);
                }
            }
        }

        return _instance;
    }

    public void SomeBusinessLogic()
    {
        Console.WriteLine($"Doing something with Value = {Value}");
    }
}

/*
=== Demo: proving thread-safety ===

Two threads race to create the Singleton at (almost) the same time, each
trying to seed it with a different value. Whichever thread wins the race
sets the value for BOTH — because there's really only one instance.

class Program
{
    static void Main()
    {
        Console.WriteLine(
            "If you see the same value twice, the singleton was reused (correct).\n" +
            "If you see two different values, two instances were created (bug).\n");

        var t1 = new Thread(() => TestSingleton("FOO"));
        var t2 = new Thread(() => TestSingleton("BAR"));

        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
    }

    static void TestSingleton(string value)
    {
        var singleton = Singleton.GetInstance(value);
        Console.WriteLine(singleton.Value);
    }
}
*/
