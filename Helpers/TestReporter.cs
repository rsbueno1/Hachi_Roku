using System.Text;
using OpenQA.Selenium;

namespace HachiRoku.SeleniumTests.Helpers;

public static class TestReporter
{
    private static readonly object LockObj = new();
    private static readonly List<TestResultItem> Results = new();
    private static string? _runFolder;

    public static string RunFolder
    {
        get
        {
            if (_runFolder is not null) return _runFolder;
            var baseDir = Path.Combine(AppContext.BaseDirectory, "TestReport");
            var screenshotsDir = Path.Combine(baseDir, "screenshots");
            Directory.CreateDirectory(screenshotsDir);
            _runFolder = baseDir;
            return _runFolder;
        }
    }

    public static string ReportFilePath => Path.Combine(RunFolder, "reporte-selenium.html");

    public static string TakeScreenshot(IWebDriver driver, string scenarioName)
    {
        var screenshotsDir = Path.Combine(RunFolder, "screenshots");
        Directory.CreateDirectory(screenshotsDir);

        var safeName = string.Concat(scenarioName.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
        var fileName = $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{safeName}.png";
        var fullPath = Path.Combine(screenshotsDir, fileName);

        var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        screenshot.SaveAsFile(fullPath);

        return $"screenshots/{fileName}";
    }

    public static void RecordResult(string testName, string status, string details, string? screenshotRelativePath)
    {
        lock (LockObj)
        {
            Results.Add(new TestResultItem
            {
                TestName = testName,
                Status = status,
                Details = details,
                ScreenshotPath = screenshotRelativePath,
                Timestamp = DateTime.Now
            });
            WriteHtmlReport();
        }
    }

    private static void WriteHtmlReport()
    {
        var total = Results.Count;
        var passed = Results.Count(r => r.Status == "PASSED");
        var failed = Results.Count(r => r.Status != "PASSED");

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html><html lang=\"es\"><head><meta charset=\"UTF-8\">");
        sb.AppendLine("<title>Reporte Selenium - Hachi Roku</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body{font-family:Arial,sans-serif;margin:24px;background:#fffaf5;color:#222}");
        sb.AppendLine("h1{color:#b8336a;margin-bottom:6px}");
        sb.AppendLine(".meta{color:#555;margin-bottom:18px;font-size:14px}");
        sb.AppendLine(".summary{display:flex;gap:16px;margin-bottom:20px;flex-wrap:wrap}");
        sb.AppendLine(".card{background:#fff;padding:14px 20px;border-radius:6px;border:1px solid #ead8e0;min-width:120px}");
        sb.AppendLine("table{width:100%;border-collapse:collapse;background:#fff}");
        sb.AppendLine("th,td{border:1px solid #e5d5dd;padding:10px;text-align:left;vertical-align:top}");
        sb.AppendLine("th{background:#f8e8ef}");
        sb.AppendLine(".pass{color:#0f5132;font-weight:bold}");
        sb.AppendLine(".fail{color:#842029;font-weight:bold}");
        sb.AppendLine("img{max-width:260px;border:1px solid #ccc;border-radius:4px;display:block}");
        sb.AppendLine("</style></head><body>");
        sb.AppendLine("<h1>Reporte de Ejecución Selenium - Hachi Roku</h1>");
        sb.AppendLine($"<div class=\"meta\">Generado: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</div>");
        sb.AppendLine($"<div class=\"summary\"><div class=\"card\">Total: <strong>{total}</strong></div>");
        sb.AppendLine($"<div class=\"card\">Exitosas: <strong class=\"pass\">{passed}</strong></div>");
        sb.AppendLine($"<div class=\"card\">Fallidas: <strong class=\"fail\">{failed}</strong></div></div>");
        sb.AppendLine("<table><thead><tr><th>Prueba</th><th>Estado</th><th>Detalle</th><th>Captura</th><th>Hora</th></tr></thead><tbody>");

        foreach (var r in Results)
        {
            var cssClass = r.Status == "PASSED" ? "pass" : "fail";
            var imgHtml = string.IsNullOrWhiteSpace(r.ScreenshotPath)
                ? "Sin captura"
                : $"<a href=\"{r.ScreenshotPath}\" target=\"_blank\"><img src=\"{r.ScreenshotPath}\" alt=\"{System.Net.WebUtility.HtmlEncode(r.TestName)}\" /></a>";

            sb.AppendLine("<tr>");
            sb.AppendLine($"<td>{System.Net.WebUtility.HtmlEncode(r.TestName)}</td>");
            sb.AppendLine($"<td class=\"{cssClass}\">{r.Status}</td>");
            sb.AppendLine($"<td>{System.Net.WebUtility.HtmlEncode(r.Details)}</td>");
            sb.AppendLine($"<td>{imgHtml}</td>");
            sb.AppendLine($"<td>{r.Timestamp:HH:mm:ss}</td>");
            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</tbody></table></body></html>");
        File.WriteAllText(ReportFilePath, sb.ToString(), Encoding.UTF8);
    }

    private sealed class TestResultItem
    {
        public string TestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string? ScreenshotPath { get; set; }
        public DateTime Timestamp { get; set; }
    }
}