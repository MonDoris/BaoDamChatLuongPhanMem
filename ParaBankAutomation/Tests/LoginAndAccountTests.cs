using NUnit.Framework;
using ParaBankAutomation.Pages;

namespace ParaBankAutomation.Tests
{
    [TestFixture]
    public class LoginAndAccountTests : BaseTest
    {
        private LoginPage loginPage;
        private RegisterPage registerPage;
        private AccountOverviewPage accountPage;

        [SetUp]
        public void Init()
        {
            loginPage = new LoginPage(driver);
            registerPage = new RegisterPage(driver);
            accountPage = new AccountOverviewPage(driver);
        }

        // Script 1: Đăng nhập thành công
        [Test]
        public void Script_01_Login_Success()
        {
            loginPage.Login("john", "demo");
            Assert.That(loginPage.IsLogoutButtonDisplayed(), Is.True, "Đăng nhập thất bại!");
        }

        // Script 2 -> 4: Gộp 3 Test Scripts đăng nhập thất bại bằng Data-Driven
        [Test]
        [TestCase("wronguser", "demo", "The username and password could not be verified.", TestName = "Script_02_Login_Fail_Wrong_User")]
        [TestCase("john", "wrongpass", "The username and password could not be verified.", TestName = "Script_03_Login_Fail_Wrong_Pass")]
        [TestCase("", "demo", "Please enter a username and password.", TestName = "Script_04_Login_Fail_Empty_User")]
        public void Login_Failures(string user, string pass, string expectedError)
        {
            loginPage.Login(user, pass);
            Assert.That(loginPage.GetErrorMessage(), Is.EqualTo(expectedError));
        }

        // Script 5: Đăng xuất
        [Test]
        public void Script_05_Logout_Success()
        {
            loginPage.Login("john", "demo");
            loginPage.ClickLogout();
            Assert.That(driver.Url.Contains("index.htm"), Is.True);
        }

        // Script 6: Đăng ký thành công
        [Test]
        public void Script_06_Register_Success()
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/register.htm");

            // Tạo username ngẫu nhiên không bao giờ trùng lặp
            string randomUser = "user" + System.DateTime.Now.Ticks.ToString();

            registerPage.FillRegistrationForm("Test", "User", "123 St", "HCM", "VN", "7000", "123", randomUser, "pwd", "pwd");
            registerPage.ClickRegister();

            // Chờ 2 giây để ParaBank kịp xử lý database và load trang mới
            System.Threading.Thread.Sleep(2000);

            Assert.That(registerPage.GetSuccessMessage(), Is.EqualTo("Your account was created successfully. You are now logged in."));
        }

        // Script 7 -> 8: Đăng ký thất bại
        [Test]
        [TestCase("", "pwd", "pwd", "First name is required.", TestName = "Script_07_Register_Fail_Empty_Name")]
        [TestCase("Test", "pwd", "wrongpwd", "Passwords did not match.", TestName = "Script_08_Register_Fail_Password_Mismatch")]
        public void Register_Failures(string name, string pass, string confirmPass, string expectedError)
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/register.htm");
            registerPage.FillRegistrationForm(name, "User", "123 St", "HCM", "VN", "7000", "123", "newuser2", pass, confirmPass);
            registerPage.ClickRegister();
            Assert.That(driver.PageSource.Contains(expectedError), Is.True);
        }

        // Script 9: Kiểm tra bảng tài khoản
        [Test]
        public void Script_09_AccountOverview_Display_List()
        {
            loginPage.Login("john", "demo");
            System.Threading.Thread.Sleep(2000);
            Assert.That(accountPage.IsAccountTableDisplayed(), Is.True);
        }

        // Script 10: Kiểm tra tổng số dư
        [Test]
        public void Script_10_AccountOverview_TotalBalance()
        {
            loginPage.Login("john", "demo");
            System.Threading.Thread.Sleep(2000);
            Assert.That(accountPage.GetTotalBalance(), Is.Not.Null.And.Not.Empty);
        }
    }
}