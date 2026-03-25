using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Threading;

namespace ParaBankAutomation.Pages
{
    public class OpenAccountPage
    {
        private IWebDriver _driver;

        // 1. Locators
        private By drpAccountType = By.Id("type");
        private By btnOpenAccount = By.XPath("//input[@value='Open New Account']");
        private By lblSuccessTitle = By.XPath("//div[@id='openAccountResult']/h1");

        // 2. Constructor
        public OpenAccountPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // 3. Actions
        public void SelectAccountType(string type)
        {
            // type truyền vào có thể là "0" (Checking) hoặc "1" (Savings)
            // Tuy nhiên với class SelectElement, ta có thể chọn thẳng bằng Text hiển thị
            var dropdown = new SelectElement(_driver.FindElement(drpAccountType));
            dropdown.SelectByText(type);
        }

        public void ClickOpenAccount()
        {
            _driver.FindElement(btnOpenAccount).Click();
            Thread.Sleep(1000); // Chờ hệ thống xử lý giao dịch mở tài khoản
        }

        public string GetSuccessMessage()
        {
            return _driver.FindElement(lblSuccessTitle).Text;
        }
    }
}