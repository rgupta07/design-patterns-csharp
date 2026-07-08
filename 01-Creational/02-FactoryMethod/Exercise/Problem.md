# Exercise: Factory Method

## Problem statement

You're building the export feature of a reporting tool. A report's *data* and the *steps around exporting it* are always the same — but the **file format** differs. You need to support exporting a report as **CSV** and as **JSON**, with more formats likely later (XML, PDF...).

Model this with the Factory Method pattern.

### Requirements

1. **Product** — define an interface `IReportExporter` with:
   - a property `string FileExtension { get; }` (e.g. `".csv"`, `".json"`)
   - a method `string Export(IReadOnlyList<string> rows)` that turns the rows into a single formatted string in that format.

2. **Concrete Products**:
   - `CsvExporter` — joins the rows with newlines (one row per line). `FileExtension` is `".csv"`.
   - `JsonExporter` — produces a JSON array of the rows, e.g. `["row1","row2"]`. `FileExtension` is `".json"`.
   (Don't worry about a real JSON library — building the string by hand is fine and actually clearer for the exercise.)

3. **Creator** — an abstract class `ReportGenerator` that:
   - declares the factory method `protected abstract IReportExporter CreateExporter();`
   - has a **concrete** method `string GenerateReport(string reportName, IReadOnlyList<string> rows)` containing the shared workflow:
     - call the factory method to get an exporter,
     - use it to export the rows,
     - return a string like:
       `"Generated {reportName}{extension}:\n{exportedContent}"`
   - `GenerateReport` must **not** reference `CsvExporter` or `JsonExporter` by name — only `IReportExporter`.

4. **Concrete Creators**:
   - `CsvReportGenerator` — returns a `CsvExporter`.
   - `JsonReportGenerator` — returns a `JsonExporter`.

## What to build

Fill in `Exercise/Solution/Program.cs`. In `Main`:
- Create some sample rows (e.g. a few `"name,amount"` strings).
- Run the same rows through both a `CsvReportGenerator` and a `JsonReportGenerator`, printing each result.

## The test that proves you got the pattern right

After you've written it, imagine adding an `XmlExporter`. Ask yourself: **can I add XML support by only *adding* new classes, without editing `ReportGenerator`, `GenerateReport`, or either existing generator?** If yes, you've implemented Factory Method correctly. If you find yourself wanting to add a `switch` or `if` on a format string somewhere, step back — that's drifting toward "Simple Factory," which is a different thing (see the README).

## Things to think about

- Why does `GenerateReport` live in the base class instead of being duplicated in each subclass?
- What exactly is the "decision" that each Concrete Creator is making, and where is it localized?
- How is this different from just passing a format enum into one big `Export` method with a `switch`?

Share your solution when ready and I'll review it against the pattern's intent.
