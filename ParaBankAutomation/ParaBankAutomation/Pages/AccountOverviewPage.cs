using OpenQA.Selenium;

namespace ParaBankAutomation.Pages
{
    public class AccountOverviewPage
    {
        private IWebDriver _driver;

        // 1. Locators
        private By tblAccounts = By.Id("accountTable");

        // Cú pháp XPath lấy tổng số dư dựa vào cấu trúc bảng của ParaBank
        private By lblTotalBalance = By.XPath("//b[contains(text(),'*Balance includes deposits that may be subject to holds')]/../../../../tbody/tr[last()]/td[2]");

        // 2. Constructor
        public AccountOverviewPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // 3. Actions
        public bool IsAccountTableDisplayed()
        {
            return _driver.FindElements(tblAccounts).Count > 0;
        }

        public string GetTotalBalance()
        {
            return _driver.FindElement(lblTotalBalance).Text;
        }
    }
}