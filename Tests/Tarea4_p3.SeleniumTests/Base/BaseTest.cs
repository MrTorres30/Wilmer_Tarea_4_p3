using System.Globalization;
using System.Text;
using AventStack.ExtentReports;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Tarea4_p3.SeleniumTests.Config;
using Tarea4_p3.SeleniumTests.Pages;

namespace Tarea4_p3.SeleniumTests.Base;

/// <summary>
/// Clase base de todas las pruebas: abre el navegador, registra pasos en el reporte,
/// toma capturas automáticas y cierra el navegador al final de cada caso.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected WebDriverWait Wait = null!;
    protected ExtentTest Reporte = null!;
    protected LoginPage Login = null!;
    protected EstudiantesPage Estudiantes = null!;
    private int _numCaptura;

    /// <summary>Historia de usuario a la que pertenece el fixture (ej. "HU-01 Iniciar sesión").</summary>
    protected abstract string HistoriaUsuario { get; }

    [SetUp]
    public void IniciarPrueba()
    {
        _numCaptura = 0;
        var ctx = TestContext.CurrentContext;
        var descripcion = ctx.Test.Properties.Get(NUnit.Framework.Internal.PropertyNames.Description) as string;
        Reporte = ReportManager.CrearPrueba(ctx.Test.Name, descripcion, HistoriaUsuario);

        Driver = DriverFactory.Crear();
        Wait = new WebDriverWait(Driver, TestSettings.DefaultTimeout);
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

        Login = new LoginPage(Driver, Wait);
        Estudiantes = new EstudiantesPage(Driver, Wait);
    }

    /// <summary>Registra un paso en el reporte (con captura) y aplica la pausa de demo.</summary>
    protected void Paso(string descripcion, bool conCaptura = false)
    {
        TestContext.Progress.WriteLine($"  -> {descripcion}");
        if (conCaptura)
        {
            var (b64, _) = TomarCaptura(descripcion);
            if (b64 != null)
            {
                Reporte.Info(descripcion, MediaEntityBuilder.CreateScreenCaptureFromBase64String(b64, descripcion).Build());
                Pausa();
                return;
            }
        }
        Reporte.Info(descripcion);
        Pausa();
    }

    protected static void Pausa()
    {
        if (TestSettings.DemoDelayMs > 0) Thread.Sleep(TestSettings.DemoDelayMs);
    }

    [TearDown]
    public void FinalizarPrueba()
    {
        var resultado = TestContext.CurrentContext.Result;
        try
        {
            CerrarAlertaPendiente();
            var (b64, archivo) = TomarCaptura("final");
            var media = b64 != null
                ? MediaEntityBuilder.CreateScreenCaptureFromBase64String(b64, "Captura final").Build()
                : null;

            switch (resultado.Outcome.Status)
            {
                case TestStatus.Passed:
                    Reporte.Pass($"Prueba superada. Captura: {Path.GetFileName(archivo)}", media);
                    break;
                case TestStatus.Failed:
                    Reporte.Fail($"Prueba fallida: {resultado.Message}", media);
                    if (!string.IsNullOrEmpty(resultado.StackTrace))
                        Reporte.Fail($"<pre>{System.Net.WebUtility.HtmlEncode(resultado.StackTrace)}</pre>");
                    break;
                default:
                    Reporte.Skip($"Prueba omitida: {resultado.Message}", media);
                    break;
            }
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    private (string? base64, string? archivo) TomarCaptura(string etiqueta)
    {
        try
        {
            var shot = ((ITakesScreenshot)Driver).GetScreenshot();
            var partes = TestContext.CurrentContext.Test.Name.Split('_');
            var id = partes.Length >= 2 ? $"{partes[0]}_{partes[1]}" : partes[0];
            var nombre = $"{id}_{++_numCaptura:00}_{Slug(etiqueta)}.png";
            var ruta = Path.Combine(TestSettings.ScreenshotsDir, nombre);
            shot.SaveAsFile(ruta);
            return (shot.AsBase64EncodedString, ruta);
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"No se pudo tomar la captura: {ex.Message}");
            return (null, null);
        }
    }

    private static string Slug(string texto)
    {
        var sinAcentos = new string(texto.Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        var limpio = new string(sinAcentos.ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray());
        while (limpio.Contains("--")) limpio = limpio.Replace("--", "-");
        limpio = limpio.Trim('-');
        return limpio.Length > 30 ? limpio[..30].TrimEnd('-') : limpio;
    }

    private void CerrarAlertaPendiente()
    {
        try { Driver.SwitchTo().Alert().Dismiss(); } catch { /* no hay alerta abierta */ }
    }
}