using Tarea4_p3.SeleniumTests.Base;
using Tarea4_p3.SeleniumTests.Pages;

namespace Tarea4_p3.SeleniumTests.Tests;

/// <summary>
/// HU-05: Como docente, quiero eliminar un estudiante (con confirmación previa)
/// para mantener el listado libre de registros que ya no son válidos.
/// </summary>
[TestFixture, Order(5)]
[Category("HU-05 Eliminar estudiante")]
public class HU05_EliminarEstudianteTests : BaseTest
{
    protected override string HistoriaUsuario => "HU-05 Eliminar estudiante";

    private FilaEstudiante _estudiante = null!;

    [SetUp]
    public void Precondicion()
    {
        Login.IniciarSesionValida();
        Estudiantes.EsperarCarga();
        _estudiante = Estudiantes.CrearEstudiante(EstudiantesPage.NuevaMatricula(), "Estudiante Eliminable", "Redes de Información", "60");
    }

    [Test, Order(1)]
    [Description("Camino feliz: al confirmar la eliminación el estudiante desaparece y el total disminuye en 1.")]
    public void HU05_CP01_EliminarConConfirmacion_CaminoFeliz()
    {
        var totalAntes = Estudiantes.TotalTarjeta();
        Paso($"Estudiante {_estudiante.Matricula} en la tabla", conCaptura: true);

        var msg = Estudiantes.Eliminar(_estudiante.Id, confirmar: true);
        Paso($"Confirmación: '{msg}' -> Aceptar");
        Assert.That(msg, Does.Contain("eliminar"));

        Estudiantes.EsperarQueNoExista(_estudiante.Matricula);
        Paso("Estudiante eliminado", conCaptura: true);
        Assert.That(Estudiantes.TotalTarjeta(), Is.EqualTo(totalAntes - 1));
    }

    [Test, Order(2)]
    [Description("Prueba negativa: al cancelar la confirmación el registro NO se elimina.")]
    public void HU05_CP02_CancelarEliminacion_Negativa()
    {
        var totalAntes = Estudiantes.TotalTarjeta();

        Estudiantes.Eliminar(_estudiante.Id, confirmar: false);
        Paso("Confirmación cancelada", conCaptura: true);

        Thread.Sleep(500);
        Assert.That(Estudiantes.BuscarFila(_estudiante.Matricula), Is.Not.Null);
        Assert.That(Estudiantes.TotalTarjeta(), Is.EqualTo(totalAntes));
    }

    [Test, Order(3)]
    [Description("Prueba de límites: eliminar el registro en la última posición de la tabla no afecta a los demás registros.")]
    public void HU05_CP03_EliminarUltimoRegistroDeLaLista_Limites()
    {
        var filasAntes = Estudiantes.TodasLasFilas();
        Assert.That(filasAntes.Last().Matricula, Is.EqualTo(_estudiante.Matricula), "El registro creado debe estar al final");
        Paso("El registro a eliminar es el último de la lista", conCaptura: true);

        Estudiantes.Eliminar(_estudiante.Id, confirmar: true);
        Estudiantes.EsperarQueNoExista(_estudiante.Matricula);

        var filasDespues = Estudiantes.TodasLasFilas();
        Paso("Último registro eliminado", conCaptura: true);
        Assert.That(filasDespues.Select(f => f.Matricula),
            Is.EqualTo(filasAntes.Take(filasAntes.Count - 1).Select(f => f.Matricula)),
            "Los demás registros deben permanecer intactos y en el mismo orden");
    }
}
