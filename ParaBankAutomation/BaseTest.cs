using NUnit.Framework;
using OpenQA.Selenium;
using ParaBankAutomation.Utilities;

namespace ParaBankAutomation.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
        }

        [TearDown]
        public void Teardown()
        {
            if (driver != null)
            {
                driver.Quit(); // Đóng browser sau khi test xong
            }
        }
    }
}