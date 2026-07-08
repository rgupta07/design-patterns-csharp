// TODO: Implement the PrintSpooler Singleton here per Exercise/Problem.md
// Replace this file with your solution.


using System.Dynamic;

var financeDept = new FinanceDepartment();
var hrDept = new HRDepartment();

financeDept.QueueFianceDocument("Finance Document #1");
financeDept.QueueFianceDocument("Finance Document #2");
hrDept.QueueHRDocument("HR Document #1");
hrDept.QueueHRDocument("HR Document #2");
financeDept.QueueFianceDocument("Finance Document #3");
financeDept.QueueFianceDocument("Finance Document #4");
hrDept.QueueHRDocument("HR Document #3");

Console.WriteLine(PrintSpooler.Instance.PendingCount);
PrintSpooler.Instance.PrintNext();
Console.WriteLine(PrintSpooler.Instance.PendingCount);
PrintSpooler.Instance.PrintNext();
PrintSpooler.Instance.PrintNext();
PrintSpooler.Instance.PrintNext();
Console.WriteLine(PrintSpooler.Instance.PendingCount);
PrintSpooler.Instance.PrintNext();
PrintSpooler.Instance.PrintNext();
PrintSpooler.Instance.PrintNext();
Console.WriteLine(PrintSpooler.Instance.PendingCount);
PrintSpooler.Instance.PrintNext();
PrintSpooler.Instance.PrintNext();


public sealed class PrintSpooler
{
    private readonly static Lazy<PrintSpooler> _printSpooler = new (() => new PrintSpooler());
    
    public static PrintSpooler Instance => _printSpooler.Value;

    private PrintSpooler() {}

    private readonly Queue<string> _documents = new ();

    public int PendingCount => _documents.Count;

    public void Enqueue(string document)
    {
        _documents.Enqueue(document);
        Console.WriteLine($"Queued: {document}");
    }

    public void PrintNext()
    {
        if(_documents.TryDequeue(out var document))
        {
            Console.WriteLine($"Printing: {document}");
            return;
        }
        Console.WriteLine($"Nothing to print.");
    }
}

public class FinanceDepartment
{
    public void QueueFianceDocument(string document)
    {
        PrintSpooler.Instance.Enqueue(document);
    }
}

public class HRDepartment 
{
    public void QueueHRDocument(string document)
    {
        PrintSpooler.Instance.Enqueue(document);
    }
}