
var csvReportGenerator = new CsvReportGenerator();
var jsonReportGenerator = new JsonReportGenerator();

var csvReport = csvReportGenerator.GenerateReport(
    "test_csv_1", 
    ["a","b","c","d"]);

var jsonReport = jsonReportGenerator.GenerateReport(
    "test_json_1", 
    ["aa","bb","cc","dd"]);

Console.WriteLine(csvReport);
Console.WriteLine(jsonReport);

public interface IReportExporter
{
    string FileExtension { get; }
    string Export(IReadOnlyList<string> rows); 
}

public class CsvExporter : IReportExporter
{
    public string FileExtension => ".csv";

    public string Export(IReadOnlyList<string> rows)
    {
        return string.Join("\n", rows);
    }
}

public class JsonExporter : IReportExporter
{
    public string FileExtension => ".json";

    public string Export(IReadOnlyList<string> rows)
    {
        return "[" + string.Join(",", rows) + "]";
    }
}

public abstract class ReportGenerator
{
    protected abstract IReportExporter CreateExporter();

    public string GenerateReport(string reportName, IReadOnlyList<string> rows)
    {
        var exporter = CreateExporter();
        return $"Generated {reportName}{exporter.FileExtension}:\n{exporter.Export(rows)}";
    }
}

public class CsvReportGenerator : ReportGenerator
{
    protected override IReportExporter CreateExporter()
    {
        return new CsvExporter();
    }

}

public class JsonReportGenerator : ReportGenerator
{
    protected override IReportExporter CreateExporter()
    {
        return new JsonExporter();
    }
}