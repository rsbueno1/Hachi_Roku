using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace HachiRoku.SeleniumTests.Helpers;

public class DulcesPag
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public DulcesPag(IWebDriver driver, int timeoutSeconds = 10)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    }

    private By NombreInput => By.Id("nombre");
    private By PrecioInput => By.Id("precio");
    private By StockInput => By.Id("stock");
    private By BtnGuardar => By.Id("btn-guardar");
    private By StatusMsg => By.Id("status-msg");
    private By ErrorMsg => By.Id("error-msg");
    private By FilasTabla => By.CssSelector("#tabla-dulces tbody tr[data-id]");

    public void CompletarFormulario(string nombre, string precio, string stock)
    {
        var txtNombre = _wait.Until(d => d.FindElement(NombreInput));
        txtNombre.Clear();
        txtNombre.SendKeys(nombre);

        var txtPrecio = _driver.FindElement(PrecioInput);
        txtPrecio.Clear();
        txtPrecio.SendKeys(precio);

        var txtStock = _driver.FindElement(StockInput);
        txtStock.Clear();
        txtStock.SendKeys(stock);
    }

    public void Guardar()
    {
        _driver.FindElement(BtnGuardar).Click();
    }

    public void CrearDulce(string nombre, string precio, string stock)
    {
        CompletarFormulario(nombre, precio, stock);
        Guardar();
        _wait.Until(d => d.FindElements(StatusMsg).Count > 0 || d.FindElements(ErrorMsg).Count > 0);
    }

    public string ObtenerMensajeExito()
    {
        return _wait.Until(d => d.FindElement(StatusMsg)).Text;
    }

    public string ObtenerMensajeError()
    {
        return _wait.Until(d => d.FindElement(ErrorMsg)).Text;
    }

    public bool ExisteDulceEnTabla(string nombre)
    {
        return _driver.FindElements(FilasTabla)
            .Any(tr => tr.FindElement(By.CssSelector("td.col-nombre")).Text.Trim() == nombre);
    }

    public void ClickEditarPorNombre(string nombre)
    {
        var fila = _wait.Until(d => d.FindElements(FilasTabla))
            .First(tr => tr.FindElement(By.CssSelector("td.col-nombre")).Text.Trim() == nombre);

        fila.FindElement(By.CssSelector("a.btn-editar")).Click();
        _wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.Id("dulce-id")).GetAttribute("value")));
    }

    public void ClickEliminarPorNombre(string nombre, bool aceptarAlerta = true)
    {
        var fila = _wait.Until(d => d.FindElements(FilasTabla))
            .First(tr => tr.FindElement(By.CssSelector("td.col-nombre")).Text.Trim() == nombre);

        fila.FindElement(By.CssSelector("a.btn-eliminar")).Click();

        var alert = _wait.Until(d => d.SwitchTo().Alert());
        if (aceptarAlerta)
        {
            alert.Accept();
            _wait.Until(d => d.FindElements(StatusMsg).Count > 0);
        }
        else
        {
            alert.Dismiss();
        }
    }
}