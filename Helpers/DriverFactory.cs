using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace HachiRoku.SeleniumTests.Helpers;

public static class DriverFactory
{
    public static IWebDriver CreateChromeDriver(bool headless = false)
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        var driver = new ChromeDriver(options);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        return driver;
    }
}