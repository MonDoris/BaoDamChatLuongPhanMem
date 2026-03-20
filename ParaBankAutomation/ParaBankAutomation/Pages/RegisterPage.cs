using OpenQA.Selenium;

namespace ParaBankAutomation.Pages
{
    public class RegisterPage
    {
        private IWebDriver _driver;

        // 1. Locators cho form Đăng ký
        private By txtFirstName = By.Id("customer.firstName");
        private By txtLastName = By.Id("customer.lastName");
        private By txtAddress = By.Id("customer.address.street");
        private By txtCity = By.Id("customer.address.city");
        private By txtState = By.Id("customer.address.state");
        private By txtZipCode = By.Id("customer.address.zipCode");
        private By txtSSN = By.Id("customer.ssn");
        private By txtUsername = By.Id("customer.username");
        private By txtPassword = By.Id("customer.password");
        private By txtConfirmPassword = By.Id("repeatedPassword");

        private By btnRegister = By.XPath("//input[@value='Register']");
        private By lblSuccessMessage = By.XPath("//div[@id='rightPanel']/p");

        // 2. Constructor
        public RegisterPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // 3. Actions
        public void FillRegistrationForm(string fName, string lName, string address, string city, string state, string zip, string ssn, string user, string pass, string confirmPass)
        {
            _driver.FindElement(txtFirstName).SendKeys(fName);
            _driver.FindElement(txtLastName).SendKeys(lName);
            _driver.FindElement(txtAddress).SendKeys(address);
            _driver.FindElement(txtCity).SendKeys(city);
            _driver.FindElement(txtState).SendKeys(state);
            _driver.FindElement(txtZipCode).SendKeys(zip);
            _driver.FindElement(txtSSN).SendKeys(ssn);
            _driver.FindElement(txtUsername).SendKeys(user);
            _driver.FindElement(txtPassword).SendKeys(pass);
            _driver.FindElement(txtConfirmPassword).SendKeys(confirmPass);
        }

        public void ClickRegister()
        {
            _driver.FindElement(btnRegister).Click();
        }

        public string GetSuccessMessage()
        {
            return _driver.FindElement(lblSuccessMessage).Text;
        }
    }
}