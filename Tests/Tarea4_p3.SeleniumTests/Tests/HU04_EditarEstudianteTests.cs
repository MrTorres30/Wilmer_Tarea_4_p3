using Tarea4_p3.SeleniumTests.Base;
using Tarea4_p3.SeleniumTests.Pages;

namespace Tarea4_p3.SeleniumTests.Tests;

/// <summary>
/// HU-04: Como docente, quiero editar los datos de un estudiante
/// para corregir errores o actualizar su calificación.
/// </summary>
[TestFixture, Order(4)]
[Category("HU-04 Editar estudiante")]
public class HU04_EditarEstudianteTests : BaseTest
{
    protected override string HistoriaUsuario => "HU-04 Editar estudiante";

    private FilaEstudiante _estudiante = null!;

    [SetUp]
    public void Precondicion()
    {
        Login.IniciarSesionValida();
        Estudiantes.EsperarCarga();
        // Cada caso trabaja sobre su propio registro para ser independiente
        _estudiante = Estudiantes.CrearEstudiante(EstudiantesPage.NuevaMatricula(), "Estudiante Editable", "Mecatrónica", "75");
    }

    [Test, Order(1)]
    [Description("Camino feliz: al modificar nombre y calificación, la tabla refleja los nuevos datos.")]
    public void HU04_CP01_EditarNombreYCalificacion_CaminoFeliz()
    {
        Estudiantes.AbrirEditar(_estudiante.Id, _estudiante.Matricula);
        Assert.That(Estudiantes.TituloModal(), Does.Contain("Editar"));
        Estudiantes.LlenarFormulario(nombre: "Estudiante Editado", calificacion: "98");
        Paso("Formulario de edición con nuevos datos", conCaptura: true);

        Estudiantes.Guardar();
        Assert.That(Estudiantes.ResolverAlerta(), Does.Contain("guardado exitosamente"));

        var fila = Estudiantes.EsperarFila(_estudiante.Matricula);
        Paso("Tabla actualizada", conCaptura: true);
        Assert.Multiple(() =>
        {
            Assert.That(fila.Nombre, Is.EqualTo("Estudiante Editado"));
            Assert.That(fila.Calificacion, Is.EqualTo("98"));
            Assert.That(fila.Id, Is.EqualTo(_estudiante.Id));
        });
    }

    [Test, Order(2)]
    [Description("Prueba negativa: dejar el nombre vacío muestra error y los datos originales no cambian.")]
    public void HU04_CP02_EditarConNombreVacio_Negativa()
    {
        Estudiantes.AbrirEditar(_estudiante.Id, _estudiante.Matricula);
        Estudiantes.LlenarFormulario(nombre: "");
        Estudiantes.Guardar();
        var msg = Estudiantes.ResolverAlerta();
        Paso($"Alerta: '{msg}'", conCaptura: true);
        Assert.That(msg, Does.Contain("obligatorios"));

        Estudiantes.Cancelar();
        var fila = Estudiantes.BuscarFila(_estudiante.Matricula)!;
        Assert.That(fila.Nombre, Is.EqualTo("Estudiante Editable"), "El nombre no debió cambiar");
    }

    [Test, Order(3)]
    [Description("Prueba de límites: la calificación 0 (límite inferior) se acepta y -1 se rechaza.")]
    public void HU04_CP03_CalificacionLimiteInferior_Limites()
    {
        // Fuera de rango: -1
        Estudiantes.AbrirEditar(_estudiante.Id, _estudiante.Matricula);
        Estudiantes.LlenarFormulario(calificacion: "-1");
        Estudiantes.Guardar();
        var msg = Estudiantes.ResolverAlerta();
        Paso($"Calificación -1 -> '{msg}'", conCaptura: true);
        Assert.That(msg, Does.Contain("rango"));
        Estudiantes.Cancelar();
        Assert.That(Estudiantes.BuscarFila(_estudiante.Matricula)!.Calificacion, Is.EqualTo("75"));

        // Límite exacto: 0
        Estudiantes.AbrirEditar(_estudiante.Id, _estudiante.Matricula);
        Estudiantes.LlenarFormulario(calificacion: "0");
        Estudiantes.Guardar();
        Assert.That(Estudiantes.ResolverAlerta(), Does.Contain("guardado exitosamente"));

        var fila = Estudiantes.EsperarFila(_estudiante.Matricula);
        Paso("Calificación 0 aceptada -> Reprobado", conCaptura: true);
        Assert.That(fila.Calificacion, Is.EqualTo("0"));
        Assert.That(fila.Estado, Does.Contain("Reprobado"));
    }
}
