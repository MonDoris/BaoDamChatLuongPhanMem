using OpenQA.Selenium;
using System.Threading;

namespace ParaBankAutomation.Pages
{
    public class FindTransactionsPage
    {
        private IWebDriver _driver;

        // 1. Locators cho các ô nhập liệu tìm kiếm
        private By txtTransactionId = By.Id("criteria.transactionId");
        private By txtDate = By.Id("criteria.onDate");
        private By txtFromDate = By.Id("criteria.fromDate");
        private By txtToDate = By.Id("criteria.toDate");
        private By txtAmount = By.Id("criteria.amount");

        // Locators cho các nút "Find Transactions" tương ứng 
        // (ParaBank có nhiều nút Find, ta dùng CssSelector dựa theo ng-click của AngularJS)
        private By btnFindById = By.CssSelector("button[ng-click*='ID']");
        private By btnFindByDate = By.CssSelector("button[ng-click*='DATE']");
        private By btnFindByDateRange = By.CssSelector("button[ng-click*='DATE_RANGE']");
        private By btnFindByAmount = By.CssSelector("button[ng-click*='AMOUNT']");

        // 2. Constructor
        public FindTransactionsPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // 3. Actions - Định nghĩa các hàm mà file Test đang gọi

        public void FindById(string transactionId)
        {
            _driver.FindElement(txtTransactionId).Clear();
            _driver.FindElement(txtTransactionId).SendKeys(transactionId);
            _driver.FindElement(btnFindById).Click();
            Thread.Sleep(1000); // Đợi kết quả load
        }

        public void FindByDate(string date)
        {
            _driver.FindElement(txtDate).Clear();
            _driver.FindElement(txtDate).SendKeys(date);
            _driver.FindElement(btnFindByDate).Click();
            Thread.Sleep(1000);
        }

        public void FindByDateRange(string fromDate, string toDate)
        {
            _driver.FindElement(txtFromDate).Clear();
            _driver.FindElement(txtFromDate).SendKeys(fromDate);

            _driver.FindElement(txtToDate).Clear();
            _driver.FindElement(txtToDate).SendKeys(toDate);

            _driver.FindElement(btnFindByDateRange).Click();
            Thread.Sleep(1000);
        }

        public void FindByAmount(string amount)
        {
            _driver.FindElement(txtAmount).Clear();
            _driver.FindElement(txtAmount).SendKeys(amount);
            _driver.FindElement(btnFindByAmount).Click();
            Thread.Sleep(1000);
        }
    }
}