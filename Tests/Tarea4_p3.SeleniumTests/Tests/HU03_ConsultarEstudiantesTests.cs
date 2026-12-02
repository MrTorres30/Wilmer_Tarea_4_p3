using Tarea4_p3.SeleniumTests.Base;

namespace Tarea4_p3.SeleniumTests.Tests;

/// <summary>
/// HU-03: Como docente, quiero consultar y buscar estudiantes por nombre, matrícula o carrera
/// para encontrar rápidamente la información que necesito.
/// </summary>
[TestFixture, Order(3)]
[Category("HU-03 Consultar estudiantes")]
public class HU03_ConsultarEstudiantesTests : BaseTest
{
    protected override string HistoriaUsuario => "HU-03 Consultar estudiantes";

    [SetUp]
    public void Precondicion()
    {
        Login.IniciarSesionValida();
        Estudiantes.EsperarCarga();
    }

    [Test, Order(1)]
    [Description("Camino feliz: el listado muestra los estudiantes y la búsqueda por nombre existente filtra correctamente.")]
    public void HU03_CP01_BuscarEstudianteExistente_CaminoFeliz()
    {
        Paso($"Listado cargado con {Estudiantes.TotalFilas()} estudiantes", conCaptura: true);
        Assert.That(Estudiantes.TotalFilas(), Is.EqualTo(Estudiantes.TotalTarjeta()));

        Estudiantes.Buscar("Harold");
        var visibles = Estudiantes.FilasVisibles();
        Paso("Búsqueda 'Harold'", conCaptura: true);

        Assert.That(visibles, Has.Count.EqualTo(1));
        Assert.That(visibles[0].Nombre, Is.EqualTo("Harold Velasquez"));
        Assert.That(visibles[0].Matricula, Is.EqualTo("2024-0789"));
    }

    [Test, Order(2)]
    [Description("Prueba negativa: buscar un estudiante inexistente no muestra ningún registro.")]
    public void HU03_CP02_BuscarEstudianteInexistente_Negativa()
    {
        Estudiantes.Buscar("NoExisteZZZ");
        Paso("Búsqueda 'NoExisteZZZ'", conCaptura: true);
        Assert.That(Estudiantes.FilasVisibles(), Is.Empty);
    }

    [Test, Order(3)]
    [Description("Prueba de límites: búsqueda de 1 solo carácter y filtro por carrera combinados; todas las filas visibles cumplen ambos criterios.")]
    public void HU03_CP03_BusquedaUnCaracterYFiltroCarrera_Limites()
    {
        Estudiantes.Buscar("a");
        var conA = Estudiantes.FilasVisibles();
        Paso($"Búsqueda de 1 carácter 'a' -> {conA.Count} filas", conCaptura: true);
        Assert.That(conA, Is.Not.Empty);
        Assert.That(conA.All(f => (f.Nombre + f.Matricula).Contains('a', StringComparison.OrdinalIgnoreCase)));

        Estudiantes.FiltrarPorCarrera("Ciberseguridad");
        var filtradas = Estudiantes.FilasVisibles();
        Paso($"Filtro 'Ciberseguridad' + 'a' -> {filtradas.Count} filas", conCaptura: true);
        Assert.That(filtradas, Is.Not.Empty);
        Assert.That(filtradas.All(f => f.Carrera == "Ciberseguridad"
                                       && (f.Nombre + f.Matricula).Contains('a', StringComparison.OrdinalIgnoreCase)));
    }
}
