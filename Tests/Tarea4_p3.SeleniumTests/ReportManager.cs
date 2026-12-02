using System.Diagnostics;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using Tarea4_p3.SeleniumTests.Config;

namespace Tarea4_p3.SeleniumTests;

/// <summary>
///   Inicializa el reporte HTML de ExtentReports.
///   genera el reporte y apaga la app.
/// </summary>
[SetUpFixture]
public class ReportManager
{
    private static ExtentReports _extent = null!;
    private static Process? _app;

    public static string ReportPath => Path.Combine(TestSettings.ReportsDir, "ReporteSelenium.html");

    [OneTimeSetUp]
    public async Task IniciarSuite()
    {
        PrepararCarpetas();

        var spark = new ExtentSparkReporter(ReportPath);
        spark.Config.DocumentTitle = "Tarea 4 - Pruebas Selenium";
        spark.Config.ReportName = "Portal Académico ITLA - Pruebas Automatizadas (Selenium C#)";
        spark.Config.Theme = Theme.Dark;
        spark.Config.TimeStampFormat = "dd/MM/yyyy HH:mm:ss";

        _extent = new ExtentReports();
        _extent.AttachReporter(spark);
        _extent.AddSystemInfo("Aplicación", "Tarea4_p3 - CRUD de Estudiantes");
        _extent.AddSystemInfo("URL", TestSettings.BaseUrl);
        _extent.AddSystemInfo("Navegador", TestSettings.Browser);
        _extent.AddSystemInfo("Framework", "Selenium WebDriver + NUnit + ExtentReports (C#)");
        _extent.AddSystemInfo("Autor", "Wilmer Torres");

        await AsegurarAppCorriendo();
    }

    [OneTimeTearDown]
    public void FinalizarSuite()
    {
        _extent.Flush();
        TestContext.Progress.WriteLine($"Reporte HTML generado en: {ReportPath}");

        if (_app is { HasExited: false })
        {
            _app.Kill(entireProcessTree: true);
            _app.Dispose();
        }
    }

    public static ExtentTest CrearPrueba(string nombre, string? descripcion, string historia)
    {
        lock (_extent)
        {
            var prueba = _extent.CreateTest(nombre, descripcion ?? "");
            prueba.AssignCategory(historia);
            return prueba;
        }
    }

    private static void PrepararCarpetas()
    {
        Directory.CreateDirectory(TestSettings.ReportsDir);
        if (Directory.Exists(TestSettings.ScreenshotsDir))
            Directory.Delete(TestSettings.ScreenshotsDir, recursive: true);
        Directory.CreateDirectory(TestSettings.ScreenshotsDir);
    }

    private static async Task AsegurarAppCorriendo()
    {
        if (await AppResponde()) return;

        var csproj = TestSettings.AppProjectFile;
        if (string.IsNullOrEmpty(csproj))
            Assert.Fail($"La app no responde en {TestSettings.BaseUrl} y no se encontró Tarea4_p3.csproj para iniciarla.");

        TestContext.Progress.WriteLine($"Iniciando la app web: dotnet run --project {csproj}");
        _app = Process.Start(new ProcessStartInfo("dotnet", $"run --project \"{csproj}\" --launch-profile http")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        });
        _app!.OutputDataReceived += (_, _) => { };
        _app.ErrorDataReceived += (_, _) => { };
        _app.BeginOutputReadLine();
        _app.BeginErrorReadLine();

        var limite = DateTime.Now.AddSeconds(120);
        while (DateTime.Now < limite)
        {
            if (await AppResponde()) return;
            await Task.Delay(1000);
        }
        Assert.Fail($"La app no levantó en {TestSettings.BaseUrl} después de 120 segundos.");
    }

    private static async Task<bool> AppResponde()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
            var r = await http.GetAsync($"{TestSettings.BaseUrl}/Login");
            return r.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
