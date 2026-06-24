using System;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using BoDi;
using TechTalk.SpecFlow;

namespace CorreiosAutomacao.Hooks;

[Binding]
public class WebDriverHooks(IObjectContainer container, ScenarioContext scenarioContext)
{
    [BeforeScenario]
    public void InitDriver()
    {
        var options = new ChromeOptions();
        // Descomente para CI/CD sem interface gráfica:
        // options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--disable-blink-features=AutomationControlled");

        var driver = new ChromeDriver(options);
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
        container.RegisterInstanceAs<IWebDriver>(driver);
    }

    [AfterScenario]
    public void QuitDriver()
    {
        var driver = container.Resolve<IWebDriver>();

        if (scenarioContext.TestError != null)
        {
            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, $"{scenarioContext.ScenarioInfo.Title}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            screenshot.SaveAsFile(file);
        }

        driver.Quit();
    }
}
