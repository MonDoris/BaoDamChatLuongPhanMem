using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Threading;

namespace ParaBankAutomation.Pages
{
    public class TransferFundsPage
    {
        private IWebDriver _driver;

        // 1. Locators cho trang Transfer Funds
        private By txtAmount = By.Id("amount");
        private By drpFromAccount = By.Id("fromAccountId");
        private By drpToAccount = By.Id("toAccountId");
        private By btnTransfer = By.XPath("//input[@value='Transfer']");

        // Locators cho màn hình báo thành công
        private By lblSuccessTitle = By.XPath("//div[@id='showResult']/h1");
        private By lblErrorMessage = By.Id("amount.errors");

        // 2. Constructor
        public TransferFundsPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // 3. Actions (Các hàm tương tác)
        public void EnterAmount(string amount)
        {
            _driver.FindElement(txtAmount).Clear();
            _driver.FindElement(txtAmount).SendKeys(amount);
        }

        // Hàm xử lý Dropdown bằng Index (chọn dòng số mấy trong danh sách)
        public void SelectFromAccountByIndex(int index)
        {
            var dropdown = new SelectElement(_driver.FindElement(drpFromAccount));
            dropdown.SelectByIndex(index);
        }

        public void SelectToAccountByIndex(int index)
        {
            var dropdown = new SelectElement(_driver.FindElement(drpToAccount));
            dropdown.SelectByIndex(index);
        }

        public void ClickTransfer()
        {
            _driver.FindElement(btnTransfer).Click();
            // Tạm dừng 1 chút để chờ hệ thống xử lý giao dịch ảo
            Thread.Sleep(1000);
        }

        // Các hàm lấy thông báo để dùng cho Assert trong Test
        public string GetSuccessMessage()
        {
            return _driver.FindElement(lblSuccessTitle).Text;
        }

        public string GetErrorMessage()
        {
            return _driver.FindElement(lblErrorMessage).Text;
        }
    }
}