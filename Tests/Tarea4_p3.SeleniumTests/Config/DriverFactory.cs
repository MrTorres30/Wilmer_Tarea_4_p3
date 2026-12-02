using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;

namespace Tarea4_p3.SeleniumTests.Config;

/// <summary>
/// Crea el WebDriver según la variable BROWSER. Brave es Chromium, así que se usa
/// ChromeDriver apuntando al ejecutable de Brave (Selenium Manager descarga el driver).
/// </summary>
public static class DriverFactory
{
    private static readonly string[] RutasBrave =
    {
        @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe",
        @"C:\Program Files (x86)\BraveSoftware\Brave-Browser\Application\brave.exe",
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            @"BraveSoftware\Brave-Browser\Application\brave.exe")
    };

    public static IWebDriver Crear()
    {
        IWebDriver driver = TestSettings.Browser switch
        {
            "edge" => new EdgeDriver(Configurar(new EdgeOptions())),
            "chrome" => new ChromeDriver(Configurar(new ChromeOptions())),
            _ => CrearBrave()
        };

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        if (!TestSettings.Headless) driver.Manage().Window.Maximize();
        return driver;
    }

    private static IWebDriver CrearBrave()
    {
        var ruta = RutasBrave.FirstOrDefault(File.Exists);
        if (ruta == null)
        {
            TestContext.Progress.WriteLine("Brave no encontrado, usando Chrome.");
            return new ChromeDriver(Configurar(new ChromeOptions()));
        }

        var opciones = Configurar(new ChromeOptions());
        opciones.BinaryLocation = ruta;
        return new ChromeDriver(opciones);
    }

    private static T Configurar<T>(T opciones) where T : OpenQA.Selenium.Chromium.ChromiumOptions
    {
        opciones.AddArgument("--window-size=1366,900");
        opciones.AddArgument("--no-first-run");
        opciones.AddArgument("--no-default-browser-check");
        opciones.AddArgument("--disable-search-engine-choice-screen");
        opciones.AddExcludedArgument("enable-automation");
        if (TestSettings.Headless) opciones.AddArgument("--headless=new");
        return opciones;
    }
}
