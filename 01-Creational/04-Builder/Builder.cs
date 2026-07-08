// Builder Pattern — bare-bones reference implementation.
//
// Shows BOTH forms:
//   Part 1 — the fluent builder (the everyday C# form, method chaining).
//   Part 2 — the classic GoF builder with a Director (reusable recipes,
//            "same construction process, different representation").
//
// Not a project on its own — a reference snippet. Copy into a console
// project (uncomment the demo at the bottom) to run it.

using System.Collections.Generic;

// ===================================================================
// PART 1 — Fluent builder
// ===================================================================

// The Product. Immutable: all getters, no public setters. The only way
// to get a valid one is through the builder.
public class Pizza
{
    public int Size { get; }
    public bool Cheese { get; }
    public IReadOnlyList<string> Toppings { get; }

    internal Pizza(int size, bool cheese, IReadOnlyList<string> toppings)
    {
        Size = size;
        Cheese = cheese;
        Toppings = toppings;
    }

    public override string ToString() =>
        $"{Size}\" pizza | cheese: {Cheese} | toppings: [{string.Join(", ", Toppings)}]";
}

public class PizzaBuilder
{
    private int _size = 12;
    private bool _cheese = true;
    private readonly List<string> _toppings = new();

    // Each step configures one thing and returns `this` so calls chain.
    public PizzaBuilder Size(int inches)        { _size = inches; return this; }
    public PizzaBuilder Cheese(bool on)         { _cheese = on; return this; }
    public PizzaBuilder AddTopping(string name) { _toppings.Add(name); return this; }

    // Validate once, construct once, hand back an immutable product.
    public Pizza Build()
    {
        if (_size <= 0)
            throw new InvalidOperationException("Pizza size must be positive.");
        return new Pizza(_size, _cheese, _toppings);
    }
}

// ===================================================================
// PART 2 — Classic GoF builder with a Director
// ===================================================================

// The Builder interface: knows HOW to perform each step, not the order.
public interface IReportBuilder
{
    void AddHeader(string title);
    void AddRow(string data);
    void AddFooter(string note);
    string GetResult();
}

public class HtmlReportBuilder : IReportBuilder
{
    private readonly System.Text.StringBuilder _sb = new();
    public void AddHeader(string title) => _sb.AppendLine($"<h1>{title}</h1>");
    public void AddRow(string data)     => _sb.AppendLine($"<p>{data}</p>");
    public void AddFooter(string note)  => _sb.AppendLine($"<footer>{note}</footer>");
    public string GetResult()           => _sb.ToString();
}

public class PlainTextReportBuilder : IReportBuilder
{
    private readonly System.Text.StringBuilder _sb = new();
    public void AddHeader(string title) => _sb.AppendLine($"=== {title} ===");
    public void AddRow(string data)     => _sb.AppendLine($"- {data}");
    public void AddFooter(string note)  => _sb.AppendLine($"({note})");
    public string GetResult()           => _sb.ToString();
}

// The Director: knows the ORDER of steps (the recipe). The SAME recipe
// drives ANY builder, producing different representations of the report.
public class ReportDirector
{
    public void BuildSalesReport(IReportBuilder builder)
    {
        builder.AddHeader("Sales Report");
        builder.AddRow("Q1: $10,000");
        builder.AddRow("Q2: $12,500");
        builder.AddFooter("Generated automatically");
    }
}

/*
=== Demo ===

class Program
{
    static void Main()
    {
        // Part 1 — fluent builder
        var pizza = new PizzaBuilder()
            .Size(14)
            .AddTopping("pepperoni")
            .AddTopping("mushrooms")
            .Build();
        Console.WriteLine(pizza);

        // Part 2 — same director recipe, two different representations
        var director = new ReportDirector();

        var html = new HtmlReportBuilder();
        director.BuildSalesReport(html);
        Console.WriteLine("\n--- HTML ---\n" + html.GetResult());

        var text = new PlainTextReportBuilder();
        director.BuildSalesReport(text);
        Console.WriteLine("--- Plain text ---\n" + text.GetResult());
    }
}
*/
