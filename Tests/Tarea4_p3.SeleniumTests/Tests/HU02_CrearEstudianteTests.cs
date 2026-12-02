using Tarea4_p3.SeleniumTests.Base;
using Tarea4_p3.SeleniumTests.Pages;

namespace Tarea4_p3.SeleniumTests.Tests;

/// <summary>
/// HU-02: Como docente, quiero registrar un nuevo estudiante
/// para llevar el control de su información académica.
/// </summary>
[TestFixture, Order(2)]
[Category("HU-02 Registrar estudiante")]
public class HU02_CrearEstudianteTests : BaseTest
{
    protected override string HistoriaUsuario => "HU-02 Registrar estudiante";

    [SetUp]
    public void Precondicion()
    {
        Login.IniciarSesionValida();
        Estudiantes.EsperarCarga();
    }

    [Test, Order(1)]
    [Description("Camino feliz: con datos válidos el estudiante se guarda y aparece en la tabla; el total aumenta en 1.")]
    public void HU02_CP01_RegistrarEstudianteValido_CaminoFeliz()
    {
        var matricula = EstudiantesPage.NuevaMatricula();
        var totalAntes = Estudiantes.TotalTarjeta();

        Estudiantes.AbrirNuevo();
        Estudiantes.LlenarFormulario(matricula, "Wilmer Selenium", "Desarrollo de Software", "85");
        Paso($"Formulario lleno con matrícula {matricula}", conCaptura: true);

        Estudiantes.Guardar();
        var msg = Estudiantes.ResolverAlerta();
        Paso($"Alerta: '{msg}'");
        Assert.That(msg, Does.Contain("guardado exitosamente"));

        var fila = Estudiantes.EsperarFila(matricula);
        Paso("El estudiante aparece en la tabla", conCaptura: true);
        Assert.Multiple(() =>
        {
            Assert.That(fila.Nombre, Is.EqualTo("Wilmer Selenium"));
            Assert.That(fila.Carrera, Is.EqualTo("Desarrollo de Software"));
            Assert.That(fila.Calificacion, Is.EqualTo("85"));
            Assert.That(fila.Estado, Does.Contain("Aprobado"));
            Assert.That(Estudiantes.TotalTarjeta(), Is.EqualTo(totalAntes + 1));
        });
    }

    [Test, Order(2)]
    [Description("Prueba negativa: una matrícula con formato inválido (24-12) es rechazada y no se registra.")]
    public void HU02_CP02_MatriculaFormatoInvalido_Negativa()
    {
        var totalAntes = Estudiantes.TotalTarjeta();

        Estudiantes.AbrirNuevo();
        Estudiantes.LlenarFormulario("24-12", "Registro Invalido", "Ciberseguridad", "80");
        Paso("Formulario con matrícula '24-12'", conCaptura: true);

        Estudiantes.Guardar();
        var msg = Estudiantes.ResolverAlerta();
        Paso($"Alerta: '{msg}'", conCaptura: true);

        Assert.That(msg, Does.Contain("formato"));
        Assert.That(Estudiantes.ModalAbierto(), Is.True, "El formulario debe seguir abierto para corregir");
        Estudiantes.Cancelar();
        Assert.That(Estudiantes.BuscarFila("24-12"), Is.Null);
        Assert.That(Estudiantes.TotalTarjeta(), Is.EqualTo(totalAntes));
    }

    [Test, Order(3)]
    [Description("Prueba de límites: la calificación 100 (límite superior) se acepta y 100.5 (fuera del rango) se rechaza.")]
    public void HU02_CP03_CalificacionLimiteSuperior_Limites()
    {
        // Fuera de rango: 100.5
        var matriculaInvalida = EstudiantesPage.NuevaMatricula();
        Estudiantes.AbrirNuevo();
        Estudiantes.LlenarFormulario(matriculaInvalida, "Limite Fuera", "Inteligencia Artificial", "100.5");
        Estudiantes.Guardar();
        var msg = Estudiantes.ResolverAlerta();
        Paso($"Calificación 100.5 -> '{msg}'", conCaptura: true);
        Assert.That(msg, Does.Contain("rango"));
        Estudiantes.Cancelar();
        Assert.That(Estudiantes.BuscarFila(matriculaInvalida), Is.Null);

        // Límite exacto: 100
        var matriculaValida = EstudiantesPage.NuevaMatricula();
        var fila = Estudiantes.CrearEstudiante(matriculaValida, "Limite Exacto", "Inteligencia Artificial", "100");
        Paso("Calificación 100 aceptada", conCaptura: true);
        Assert.That(fila.Calificacion, Is.EqualTo("100"));
    }
}
