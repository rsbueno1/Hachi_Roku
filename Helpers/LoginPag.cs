using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace HachiRoku.SeleniumTests.Helpers;

public class LoginPag
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private readonly By _usuarioInput;
    private readonly By _passwordInput;
    private readonly By _submitButton;
    private readonly By _errorAlert;

    public LoginPag(
        IWebDriver driver,
        By? usuarioInput = null,
        By? passwordInput = null,
        By? submitButton = null,
        By? errorAlert = null)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        _usuarioInput = usuarioInput ?? By.CssSelector("input[name='usuario'], input[name='email'], #usuario, #email");
        _passwordInput = passwordInput ?? By.CssSelector("input[type='password'], input[name='clave'], input[name='contrasena'], input[name='pass']");
        _submitButton = submitButton ?? By.CssSelector("button[type='submit'], input[type='submit']");
        _errorAlert = errorAlert ?? By.CssSelector(".alert-danger, .alert, .error, #error-msg");
    }

    public void Abrir(string url)
    {
        _driver.Navigate().GoToUrl(url);
    }

    public void IniciarSesion(string usuario, string password)
    {
        var userField = _wait.Until(d => d.FindElement(_usuarioInput));
        userField.Clear();
        userField.SendKeys(usuario);

        var passField = _wait.Until(d => d.FindElement(_passwordInput));
        passField.Clear();
        passField.SendKeys(password);

        _driver.FindElement(_submitButton).Click();
    }

    public bool MuestraMensajeError()
    {
        try
        {
            var alert = _wait.Until(d => d.FindElement(_errorAlert));
            return alert.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }
}