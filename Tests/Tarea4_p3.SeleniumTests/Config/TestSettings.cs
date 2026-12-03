namespace Tarea4_p3.SeleniumTests.Config;

/// <summary>
/// Configuración central de la suite. Todo se puede sobreescribir con variables de entorno:
///   BASE_URL       -> URL de la app (por defecto http://localhost:5038)
///   BROWSER        -> brave | es ek que tengo| 
///   HEADLESS       -> 1 para correr sin ventana
///   DEMO_DELAY_MS  -> pausa (ms) entre pasos, útil para grabar el video
/// </summary>
public static class TestSettings
{
    public static string BaseUrl =>
        (Environment.GetEnvironmentVariable("BASE_URL") ?? "http://localhost:5038").TrimEnd('/');

    public static string Browser =>
        (Environment.GetEnvironmentVariable("BROWSER") ?? "brave").Trim().ToLowerInvariant();

    public static bool Headless =>
        Environment.GetEnvironmentVariable("HEADLESS") == "1";

    public static int DemoDelayMs =>
        int.TryParse(Environment.GetEnvironmentVariable("DEMO_DELAY_MS"), out var ms) ? ms : 0;

    public static TimeSpan DefaultTimeout => TimeSpan.FromSeconds(20);
    
    public const string UsuarioValido = "admin";
    public const string PasswordValido = "admin123";

    /// <summary>Carpeta del proyecto de pruebas (donde está el .csproj).</summary>
    public static string ProjectDir
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !dir.GetFiles("Tarea4_p3.SeleniumTests.csproj").Any())
                dir = dir.Parent;
            return dir?.FullName ?? AppContext.BaseDirectory;
        }
    }

    /// <summary>Carpeta raíz del repositorio (donde está Tarea4_p3.csproj de la app web).</summary>
    public static string AppProjectFile
    {
        get
        {
            var dir = new DirectoryInfo(ProjectDir);
            while (dir != null && !dir.GetFiles("Tarea4_p3.csproj").Any())
                dir = dir.Parent;
            return dir == null ? "" : Path.Combine(dir.FullName, "Tarea4_p3.csproj");
        }
    }

    public static string ReportsDir => Path.Combine(ProjectDir, "Reports");
    public static string ScreenshotsDir => Path.Combine(ReportsDir, "Screenshots");
}
