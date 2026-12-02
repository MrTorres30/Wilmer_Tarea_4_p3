using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Tarea4_p3.SeleniumTests.Pages;

/// <summary>Datos de una fila de la tabla de estudiantes.</summary>
public record FilaEstudiante(int Id, string Matricula, string Nombre, string Carrera, string Calificacion, string Estado);

/// <summary>Page Object de la pantalla /Index (CRUD de estudiantes).</summary>
public class EstudiantesPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private static readonly By BtnNuevo = By.Id("btnNuevo");
    private static readonly By BtnGuardar = By.Id("btnGuardar");
    private static readonly By BtnCancelar = By.Id("btnCancelar");
    private static readonly By Modal = By.Id("modalEstudiante");
    private static readonly By ModalTitulo = By.Id("modalTitulo");
    private static readonly By TxtMatricula = By.Id("txtMatricula");
    private static readonly By TxtNombre = By.Id("txtNombre");
    private static readonly By SlcCarrera = By.Id("slcCarrera");
    private static readonly By TxtCalificacion = By.Id("txtCalificacion");
    private static readonly By TxtBuscar = By.Id("txtBuscar");
    private static readonly By FiltroCarrera = By.Id("filtroCarrera");
    private static readonly By FilasTabla = By.CssSelector("#tablaEstudiantes tr");
    private static readonly By CardTotal = By.Id("cardTotal");

    private static readonly Random Aleatorio = new();
    private static readonly HashSet<string> MatriculasUsadas = new();

    public EstudiantesPage(IWebDriver driver, WebDriverWait wait)
    {
        _driver = driver;
        _wait = wait;
    }

    /// <summary>Genera una matrícula única y válida (AAAA-NNNN) para no chocar con otros casos.</summary>
    public static string NuevaMatricula()
    {
        lock (MatriculasUsadas)
        {
            string m;
            do { m = $"2099-{Aleatorio.Next(1000, 9999)}"; } while (!MatriculasUsadas.Add(m));
            return m;
        }
    }

    // ---------- Lectura ----------

    public void EsperarCarga() =>
        _wait.Until(d => d.FindElements(FilasTabla).Count > 0 && d.FindElement(CardTotal).Text != "0");

    public int TotalTarjeta() => int.Parse(_driver.FindElement(CardTotal).Text);

    public int TotalFilas() => _driver.FindElements(FilasTabla).Count;

    public IReadOnlyList<FilaEstudiante> FilasVisibles() =>
        Leer(d => d.FindElements(FilasTabla).Where(f => f.Displayed).Select(Mapear).ToList());

    public IReadOnlyList<FilaEstudiante> TodasLasFilas() =>
        Leer(d => d.FindElements(FilasTabla).Select(Mapear).ToList());

    /// <summary>La tabla se re-dibuja por JS; si un elemento queda "stale" se reintenta.</summary>
    private T Leer<T>(Func<IWebDriver, T> lectura) where T : class =>
        _wait.Until(d => { try { return lectura(d); } catch (StaleElementReferenceException) { return null; } })!;

    public FilaEstudiante? BuscarFila(string matricula)
    {
        for (var intento = 0; ; intento++)
        {
            try
            {
                var fila = _driver.FindElements(By.CssSelector($"#tablaEstudiantes tr[data-matricula='{matricula}']")).FirstOrDefault();
                return fila == null ? null : Mapear(fila);
            }
            catch (StaleElementReferenceException) when (intento < 5)
            {
                Thread.Sleep(200);
            }
        }
    }

    public FilaEstudiante EsperarFila(string matricula) => _wait.Until(_ => BuscarFila(matricula))!;

    public void EsperarQueNoExista(string matricula) => _wait.Until(_ => BuscarFila(matricula) == null);

    // ---------- Formulario (modal) ----------

    public void AbrirNuevo()
    {
        _driver.FindElement(BtnNuevo).Click();
        EsperarModalVisible();
    }

    public void AbrirEditar(int id, string matriculaEsperada)
    {
        ClickSeguro(By.Id($"btnEditar-{id}"));
        EsperarModalVisible();
        _wait.Until(d => d.FindElement(TxtMatricula).GetAttribute("value") == matriculaEsperada);
    }

    public string TituloModal() => _driver.FindElement(ModalTitulo).Text;

    public void LlenarFormulario(string? matricula = null, string? nombre = null, string? carrera = null, string? calificacion = null)
    {
        if (matricula != null) Escribir(TxtMatricula, matricula);
        if (nombre != null) Escribir(TxtNombre, nombre);
        if (carrera != null) new SelectElement(_driver.FindElement(SlcCarrera)).SelectByValue(carrera);
        if (calificacion != null) Escribir(TxtCalificacion, calificacion);
    }

    public void Guardar() => _driver.FindElement(BtnGuardar).Click();

    public void Cancelar()
    {
        _driver.FindElement(BtnCancelar).Click();
        _wait.Until(d => !d.FindElement(Modal).Displayed);
    }

    public bool ModalAbierto() => _driver.FindElement(Modal).Displayed;

    /// <summary>Espera un alert/confirm del navegador, devuelve su texto y lo acepta o cancela.</summary>
    public string ResolverAlerta(bool aceptar = true)
    {
        var alerta = _wait.Until(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        })!;
        var texto = alerta.Text;
        if (aceptar) alerta.Accept(); else alerta.Dismiss();
        return texto;
    }

    /// <summary>Flujo completo de creación válida (usado como precondición).</summary>
    public FilaEstudiante CrearEstudiante(string matricula, string nombre, string carrera, string calificacion)
    {
        AbrirNuevo();
        LlenarFormulario(matricula, nombre, carrera, calificacion);
        Guardar();
        ResolverAlerta();
        return EsperarFila(matricula);
    }

    // ---------- Eliminar ----------

    public string Eliminar(int id, bool confirmar)
    {
        ClickSeguro(By.Id($"btnEliminar-{id}"));
        return ResolverAlerta(confirmar);
    }

    // ---------- Búsqueda / filtros ----------

    public void Buscar(string texto)
    {
        var el = _driver.FindElement(TxtBuscar);
        el.Clear();
        el.SendKeys(texto);
    }

    public void FiltrarPorCarrera(string carrera) =>
        new SelectElement(_driver.FindElement(FiltroCarrera)).SelectByValue(carrera);

    // ---------- Helpers ----------

    /// <summary>Centra el botón en pantalla antes de hacer clic (evita que el footer lo tape).</summary>
    private void ClickSeguro(By locator)
    {
        var el = _wait.Until(d => d.FindElement(locator));
        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
        _wait.Until(_ => { try { el.Click(); return true; } catch (ElementClickInterceptedException) { return false; } });
    }

    private void EsperarModalVisible()
    {
        _wait.Until(d =>
        {
            var m = d.FindElement(Modal);
            return m.Displayed && (m.GetAttribute("class") ?? "").Contains("show");
        });
        // Espera a que termine la animación "fade" de Bootstrap
        _wait.Until(d => ((IJavaScriptExecutor)d)
            .ExecuteScript("return getComputedStyle(document.getElementById('modalEstudiante')).opacity")?.ToString() == "1");
        _wait.Until(d => d.FindElement(TxtMatricula).Displayed && d.FindElement(TxtMatricula).Enabled);
    }

    private void Escribir(By locator, string texto)
    {
        var el = _driver.FindElement(locator);
        el.Clear();
        if (texto.Length > 0) el.SendKeys(texto);
    }

    private static FilaEstudiante Mapear(IWebElement fila)
    {
        var celdas = fila.FindElements(By.TagName("td"));
        var id = int.Parse((fila.GetAttribute("id") ?? "fila-0").Replace("fila-", ""));
        string Texto(int i) => celdas[i].GetAttribute("textContent")!.Trim();
        return new FilaEstudiante(id, Texto(0), Texto(1), Texto(2), Texto(3), Texto(4));
    }
}
