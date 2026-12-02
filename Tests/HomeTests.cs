using NUnit.Framework;
using OpenQA.Selenium;
using HachiRoku.SeleniumTests.Helpers;

namespace HachiRoku.SeleniumTests.Tests;

[TestFixture]
public class HomeTests
{
    private IWebDriver _driver = null!;
    private const string BaseUrl = "http://localhost/hachi_roku/";

    [SetUp]
    public void SetUp()
    {
        _driver = DriverFactory.CreateChromeDriver();
    }

    [Test]
    public void PaginaPrincipal_DeberiaCargarCorrectamente()
    {
        _driver.Navigate().GoToUrl(BaseUrl);
        Assert.That(_driver.Title, Is.Not.Empty);
    }

    [TearDown]
    public void TearDown()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}