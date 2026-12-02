using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;

namespace GestionProductosCRUD.Tests.Utils
{
    public static class ReportManager
    {
        private static ExtentReports? _extent;
        private static readonly object _lock = new();

        public static string SolutionRoot =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

        public static string ReportsFolder => Path.Combine(SolutionRoot, "reports");
        public static string ScreenshotsFolder => Path.Combine(SolutionRoot, "screenshots");

        public static ExtentReports GetExtent()
        {
            lock (_lock)
            {
                if (_extent == null)
                {
                    Directory.CreateDirectory(ReportsFolder);
                    Directory.CreateDirectory(ScreenshotsFolder);

                    var reportPath = Path.Combine(ReportsFolder, "reporte.html");
                    var spark = new ExtentSparkReporter(reportPath);
                    spark.Config.DocumentTitle = "Reporte de Pruebas Automatizadas - Selenium";
                    spark.Config.ReportName = "Tarea 4: GestionProductosCRUD (Login + CRUD)";
                    spark.Config.Theme = Theme.Dark;

                    _extent = new ExtentReports();
                    _extent.AttachReporter(spark);
                    _extent.AddSystemInfo("Aplicación", "GestionProductosCRUD (ASP.NET Core MVC)");
                    _extent.AddSystemInfo("Navegador", "Google Chrome");
                    _extent.AddSystemInfo("Framework", "Selenium WebDriver 4 + NUnit");
                }

                return _extent;
            }
        }

        public static void Flush()
        {
            lock (_lock)
            {
                _extent?.Flush();
            }
        }
    }
}