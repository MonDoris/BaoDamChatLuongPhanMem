using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace ParaBankAutomation.Utilities
{
    public class DriverFactory
    {
        public static IWebDriver InitDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized"); // Mở full màn hình

            IWebDriver driver = new ChromeDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10); // Đợi element xuất hiện
            return driver;
        }
    }
}