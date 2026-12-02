using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using HachiRoku.SeleniumTests.Helpers;

namespace HachiRoku.SeleniumTests.Tests;

[TestFixture]
public class CRUDtests
{
    private IWebDriver _driver = null!;
    private LoginPag _loginPage = null!;
    private DulcesPag _dulcesPage = null!;

    private const string LoginUrl = "http://localhost/hachi_roku/login.php";
    private const string IndexUrl = "http://localhost/hachi_roku/index.php";

    [SetUp]
    public void SetUp()
    {
        _driver = DriverFactory.CreateChromeDriver();
        _loginPage = new LoginPag(_driver);
        _dulcesPage = new DulcesPag(_driver);

        _loginPage.Abrir(LoginUrl);
        _loginPage.IniciarSesion("rsbueno", "PrendaLinda02@");

        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("index.php"));
    }

    [Test]
    public void HU02_CrearDulce_CaminoFeliz_RegistraYListaEnCatalogo()
    {
        var nombre = "Mochi Fresa " + Guid.NewGuid().ToString("N")[..6];
        _dulcesPage.CrearDulce(nombre, "150.50", "25");

        Assert.Multiple(() =>
        {
            Assert.That(_dulcesPage.ObtenerMensajeExito(), Does.Contain("registrado correctamente"));
            Assert.That(_dulcesPage.ExisteDulceEnTabla(nombre), Is.True);
        });
    }

    [Test]
    public void HU02_CrearDulce_PruebaNegativa_CamposVaciosMuestraError()
    {
        _dulcesPage.CrearDulce("", "", "");

        Assert.That(_dulcesPage.ObtenerMensajeError(), Does.Contain("obligatorios"));
    }

    [Test]
    public void HU03_LeerCatalogo_CaminoFeliz_MuestraTablaYRegistros()
    {
        _driver.Navigate().GoToUrl(IndexUrl);
        var tablaVisible = _driver.FindElement(By.Id("tabla-dulces")).Displayed;

        Assert.That(tablaVisible, Is.True);
    }

    [Test]
    public void HU04_ActualizarDulce_CaminoFeliz_ModificaPrecioYStock()
    {
        var nombreOriginal = "Dango Matcha " + Guid.NewGuid().ToString("N")[..6];
        var nombreActualizado = nombreOriginal + " Editado";

        _dulcesPage.CrearDulce(nombreOriginal, "120.00", "10");
        _dulcesPage.ClickEditarPorNombre(nombreOriginal);
        _dulcesPage.CompletarFormulario(nombreActualizado, "180.75", "40");
        _dulcesPage.Guardar();

        Assert.Multiple(() =>
        {
            Assert.That(_dulcesPage.ObtenerMensajeExito(), Does.Contain("actualizado correctamente"));
            Assert.That(_dulcesPage.ExisteDulceEnTabla(nombreActualizado), Is.True);
        });
    }

    [Test]
    public void HU05_EliminarDulce_CaminoFeliz_EliminaRegistroDelCatalogo()
    {
        var nombre = "Taiyaki Temp " + Guid.NewGuid().ToString("N")[..6];
        _dulcesPage.CrearDulce(nombre, "95.00", "15");
        _dulcesPage.ClickEliminarPorNombre(nombre, aceptarAlerta: true);

        Assert.Multiple(() =>
        {
            Assert.That(_dulcesPage.ObtenerMensajeExito(), Does.Contain("eliminado correctamente"));
            Assert.That(_dulcesPage.ExisteDulceEnTabla(nombre), Is.False);
        });
    }

    [Test]
    public void HU06_LimitesDulce_Nombre81Caracteres_RechazaPorLongitud()
    {
        var nombre81Chars = new string('A', 81);
        _dulcesPage.CrearDulce(nombre81Chars, "50.00", "10");

        Assert.That(_dulcesPage.ObtenerMensajeError(), Does.Contain("entre 2 y 80 caracteres"));
    }

    [Test]
    public void HU06_LimitesDulce_PrecioCeroYStockMax_RechazaPrecioInvalido()
    {
        _dulcesPage.CrearDulce("Caramelo Limite", "0", "100000");

        Assert.That(_dulcesPage.ObtenerMensajeError(), Does.Contain("mayor que 0"));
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
            // Evita ocultar el resultado principal si falla la captura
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