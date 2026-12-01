
using System;

// 1. Create an interface
public interface IReportFormatter
{
    string FormatReport(string content);
}

// 2. PDF Formatter
public class PdfFormatter : IReportFormatter
{
    public string FormatReport(string content)
    {
        Console.WriteLine("Formatting report as PDF...");
        return "[PDF REPORT]\n" + content;
    }
}

// 3. Word Formatter
public class WordFormatter : IReportFormatter
{
    public string FormatReport(string content)
    {
        Console.WriteLine("Formatting report as Word...");
        return "[WORD REPORT]\n" + content;
    }
}

// 4. Plain Text Formatter
public class PlainTextFormatter : IReportFormatter
{
    public string FormatReport(string content)
    {
        Console.WriteLine("Formatting report as Plain Text...");
        return content;
    }
}

// 5. Report Manager
public class ReportManager
{
    private readonly IReportFormatter _formatter;

    public ReportManager(IReportFormatter formatter)
    {
        _formatter = formatter;
    }

    public string GenerateReport(string content)
    {
        return _formatter.FormatReport(content);
    }
}

// 6. Report Saver
public class ReportSaver
{
    public void SaveToFile(string content, string filename)
    {
        File.WriteAllText(filename, content);
        Console.WriteLine($"Report successfully saved to {filename}");
    }
}

// 7. Main Method
class Program
{
    static void Main(string[] args)
    {
        // Test PDF Formatter
        IReportFormatter pdf = new PdfFormatter();
        ReportManager pdfManager = new ReportManager(pdf);
        string pdfReport = pdfManager.GenerateReport();
        Console.WriteLine(pdfReport);

        // Test Word Formatter
        IReportFormatter word = new WordFormatter();
        ReportManager wordManager = new ReportManager(word);
        string wordReport = wordManager.GenerateReport();
        Console.WriteLine(wordReport);

        // Test Plain Text Formatter
        IReportFormatter text = new PlainTextFormatter();
        ReportManager textManager = new ReportManager(text);
        string textReport = textManager.GenerateReport();
        Console.WriteLine(textReport);

        // Save the report separately
        ReportSaver saver = new ReportSaver();
        saver.SaveToFile(pdfReport, "report.pdf");

        Console.WriteLine("All reports generated successfully!");
    }
}