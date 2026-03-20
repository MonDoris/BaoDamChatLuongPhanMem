using OpenQA.Selenium;

namespace ParaBankAutomation.Pages
{
    public class BillPayPage
    {
        private IWebDriver _driver;

        // 1. Locators
        private By txtPayeeName = By.Name("payee.name");
        private By txtAddress = By.Name("payee.address.street");
        private By txtCity = By.Name("payee.address.city");
        private By txtState = By.Name("payee.address.state");
        private By txtZipCode = By.Name("payee.address.zipCode");
        private By txtPhone = By.Name("payee.phoneNumber");
        private By txtAccount = By.Name("payee.accountNumber");
        private By txtVerifyAccount = By.Name("verifyAccount");
        private By txtAmount = By.Name("amount");
        private By btnSendPayment = By.XPath("//input[@value='Send Payment']");

        // Locators cho phần validation message
        private By lblSuccessTitle = By.XPath("//div[@id='billpayResult']/h1");

        public BillPayPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // 2. Actions
        public void FillBillPayForm(string name, string address, string city, string state, string zip, string phone, string account, string verifyAccount, string amount)
        {
            _driver.FindElement(txtPayeeName).SendKeys(name);
            _driver.FindElement(txtAddress).SendKeys(address);
            _driver.FindElement(txtCity).SendKeys(city);
            _driver.FindElement(txtState).SendKeys(state);
            _driver.FindElement(txtZipCode).SendKeys(zip);
            _driver.FindElement(txtPhone).SendKeys(phone);
            _driver.FindElement(txtAccount).SendKeys(account);
            _driver.FindElement(txtVerifyAccount).SendKeys(verifyAccount);
            _driver.FindElement(txtAmount).SendKeys(amount);
        }

        public void ClickSendPayment()
        {
            _driver.FindElement(btnSendPayment).Click();
        }

        public string GetSuccessMessage()
        {
            return _driver.FindElement(lblSuccessTitle).Text;
        }

        // Hàm lấy lỗi linh hoạt dựa trên tên trường (Ví dụ: "payee.name.errors")
        public string GetValidationError(string errorFieldName)
        {
            return _driver.FindElement(By.Id(errorFieldName)).Text;
        }
    }
}