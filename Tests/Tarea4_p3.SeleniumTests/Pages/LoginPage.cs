using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Tarea4_p3.SeleniumTests.Config;

namespace Tarea4_p3.SeleniumTests.Pages;

/// <summary>Page Object de la pantalla /Login.</summary>
public class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private static readonly By TxtUsuario = By.Id("txtUsuario");
    private static readonly By TxtPassword = By.Id("txtPassword");
    private static readonly By BtnIngresar = By.Id("btnIngresar");
    private static readonly By MsgAlerta = By.Id("msgAlerta");
    private static readonly By TxtAlerta = By.Id("txtAlertaMensaje");

    public LoginPage(IWebDriver driver, WebDriverWait wait)
    {
        _driver = driver;
        _wait = wait;
    }

    public void Abrir()
    {
        _driver.Navigate().GoToUrl($"{TestSettings.BaseUrl}/Login");
        _wait.Until(d => d.FindElement(TxtUsuario).Displayed);
    }

    public void Ingresar(string usuario, string password)
    {
        Escribir(TxtUsuario, usuario);
        Escribir(TxtPassword, password);
        _driver.FindElement(BtnIngresar).Click();
    }

    /// <summary>Espera a que aparezca el mensaje de alerta y devuelve (texto, clases css).</summary>
    public (string Texto, string Clase) LeerMensaje()
    {
        _wait.Until(d => !d.FindElement(MsgAlerta).GetAttribute("class")!.Contains("d-none"));
        var alerta = _driver.FindElement(MsgAlerta);
        return (_driver.FindElement(TxtAlerta).Text, alerta.GetAttribute("class") ?? "");
    }

    public void EsperarRedireccionAIndex() =>
        _wait.Until(d => d.Url.Contains("/Index", StringComparison.OrdinalIgnoreCase));

    public bool SigueEnLogin() => _driver.Url.Contains("/Login", StringComparison.OrdinalIgnoreCase);

    /// <summary>Atajo: login válido completo (precondición de las pruebas CRUD).</summary>
    public void IniciarSesionValida()
    {
        Abrir();
        Ingresar(TestSettings.UsuarioValido, TestSettings.PasswordValido);
        EsperarRedireccionAIndex();
    }

    private void Escribir(By locator, string texto)
    {
        var el = _driver.FindElement(locator);
        el.Clear();
        if (!string.IsNullOrEmpty(texto)) el.SendKeys(texto);
    }
}
