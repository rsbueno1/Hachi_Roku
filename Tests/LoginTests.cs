using System.IO;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using HachiRoku.SeleniumTests.Helpers;

namespace HachiRoku.SeleniumTests.Tests;

[TestFixture]
public class LoginTests
{
    private IWebDriver _driver = null!;
    private LoginPag _loginPage = null!;

    private const string LoginUrl = "http://localhost/hachi_roku/login.php";

    [SetUp]
    public void SetUp()
    {
        _driver = DriverFactory.CreateChromeDriver();
        _loginPage = new LoginPag(_driver);
        _loginPage.Abrir(LoginUrl);
    }

    [Test]
    public void Login_ConCredencialesValidas_RedirigeAlPanel()
    {
        _loginPage.IniciarSesion("rsbueno", "PrendaLinda02@");

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        try
        {
            wait.Until(d => !d.Url.Contains("login.php"));
        }
        catch (WebDriverTimeoutException)
        {
            Directory.CreateDirectory(@"C:\temp");
            TestContext.Out.WriteLine($"URL final: {_driver.Url}");
            TestContext.Out.WriteLine($"Título: {_driver.Title}");
            ((ITakesScreenshot)_driver).GetScreenshot().SaveAsFile(@"C:\temp\login_fail.png");
            throw;
        }

        TestContext.Out.WriteLine($"Redirigió a: {_driver.Url}");
        Assert.That(_driver.Url, Does.Not.Contain("login.php"));
    }

    [Test]
    public void Login_ConCredencialesInvalidas_MuestraError()
    {
        _loginPage.IniciarSesion("usuario_falso", "clave_incorrecta");

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(d => _loginPage.MuestraMensajeError());

        Assert.Multiple(() =>
        {
            Assert.That(_driver.Url, Does.Contain("login.php"));
            Assert.That(_loginPage.MuestraMensajeError(), Is.True);
        });
    }

    [Test]
    public void Login_CamposVacios_PermaneceEnLogin()
    {
        _loginPage.IniciarSesion("", "");

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("login.php"));

        Assert.That(_driver.Url, Does.Contain("login.php"));
    }

    [TearDown]
    public void TearDown()
    {
        string? screenshotRelPath = null;
        try
        {
            if (_driver is not null)
            {
                screenshotRelPath = TestReporter.TakeScreenshot(_driver, TestContext.CurrentContext.Test.Name);
            }
        }
        catch
        {
            // Evita ocultar el resultado de la prueba si falla la captura
        }

        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        var statusText = outcome == TestStatus.Passed ? "PASSED" : "FAILED";
        var message = string.IsNullOrWhiteSpace(TestContext.CurrentContext.Result.Message)
            ? "Ejecución completada correctamente."
            : TestContext.CurrentContext.Result.Message;

        TestReporter.RecordResult(
            TestContext.CurrentContext.Test.Name,
            statusText,
            message,
            screenshotRelPath
        );

        _driver?.Quit();
        _driver?.Dispose();
    }
}