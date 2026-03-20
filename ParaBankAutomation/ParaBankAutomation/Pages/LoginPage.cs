using OpenQA.Selenium;

namespace ParaBankAutomation.Pages
{
    public class LoginPage
    {
        private IWebDriver driver;

        // 1. Locators
        private By txtUsername = By.Name("username");
        private By txtPassword = By.Name("password");
        private By btnLogin = By.XPath("//input[@value='Log In']");
        private By lblErrorMessage = By.ClassName("error");
        private By lnkLogout = By.LinkText("Log Out");

        // 2. Constructor
        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // 3. Actions
        public void Login(string username, string password)
        {
            driver.FindElement(txtUsername).SendKeys(username);
            driver.FindElement(txtPassword).SendKeys(password);
            driver.FindElement(btnLogin).Click();
        }

        public string GetErrorMessage()
        {
            return driver.FindElement(lblErrorMessage).Text;
        }

        public bool IsLogoutButtonDisplayed()
        {
            return driver.FindElement(lnkLogout).Displayed;
        }
        public void ClickLogout()
        {
            driver.FindElement(lnkLogout).Click();
        }
    }
}