using Tarea4_p3.SeleniumTests.Base;
using Tarea4_p3.SeleniumTests.Config;

namespace Tarea4_p3.SeleniumTests.Tests;

/// <summary>
/// HU-01: Como docente, quiero iniciar sesión con mi usuario y contraseña
/// para acceder al portal de gestión de estudiantes.
/// </summary>
[TestFixture, Order(1)]
[Category("HU-01 Iniciar sesión")]
public class HU01_LoginTests : BaseTest
{
    protected override string HistoriaUsuario => "HU-01 Iniciar sesión";

    [Test, Order(1)]
    [Description("Camino feliz: con credenciales válidas (admin/admin123) el sistema muestra éxito y redirige a /Index.")]
    public void HU01_CP01_LoginValido_CaminoFeliz()
    {
        Login.Abrir();
        Paso("Se abre la pantalla de Login", conCaptura: true);

        Login.Ingresar(TestSettings.UsuarioValido, TestSettings.PasswordValido);
        var (texto, clase) = Login.LeerMensaje();
        Paso($"Mensaje mostrado: '{texto}'", conCaptura: true);

        Assert.That(clase, Does.Contain("alert-success"));
        Assert.That(texto, Does.Contain("exitosa"));

        Login.EsperarRedireccionAIndex();
        Estudiantes.EsperarCarga();
        Paso("Redirigido al listado de estudiantes", conCaptura: true);
        Assert.That(Estudiantes.TotalFilas(), Is.GreaterThan(0));
    }

    [Test, Order(2)]
    [Description("Prueba negativa: con contraseña incorrecta el sistema muestra error y NO permite el acceso.")]
    public void HU01_CP02_LoginPasswordIncorrecto_Negativa()
    {
        Login.Abrir();
        Login.Ingresar(TestSettings.UsuarioValido, "claveIncorrecta");
        var (texto, clase) = Login.LeerMensaje();
        Paso($"Mensaje mostrado: '{texto}'", conCaptura: true);

        Assert.That(clase, Does.Contain("alert-danger"));
        Assert.That(texto, Does.Contain("Credenciales incorrectas"));

        Thread.Sleep(1000); // confirmar que no hay redirección
        Assert.That(Login.SigueEnLogin(), Is.True, "No debió redirigir con credenciales inválidas");
    }

    [Test, Order(3)]
    [Description("Prueba de límites: campos vacíos y campos con solo espacios son rechazados como obligatorios.")]
    public void HU01_CP03_LoginCamposVaciosYEspacios_Limites()
    {
        Login.Abrir();

        Login.Ingresar("", "");
        var (texto, clase) = Login.LeerMensaje();
        Paso($"Campos vacíos -> '{texto}'", conCaptura: true);
        Assert.That(clase, Does.Contain("alert-warning"));
        Assert.That(texto, Does.Contain("obligatorios"));

        Login.Ingresar("   ", "   ");
        (texto, clase) = Login.LeerMensaje();
        Paso($"Solo espacios -> '{texto}'", conCaptura: true);
        Assert.That(texto, Does.Contain("obligatorios"));
        Assert.That(Login.SigueEnLogin(), Is.True);
    }
}
