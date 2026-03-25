using NUnit.Framework;
using ParaBankAutomation.Pages;

namespace ParaBankAutomation.Tests
{
    [TestFixture]
    public class LoginTests : BaseTest // Kế thừa để tự động mở/đóng browser
    {
        private LoginPage loginPage;

        [SetUp]
        public void InitPage()
        {
            // Tạo object LoginPage trước mỗi test case
            loginPage = new LoginPage(driver);
        }

        [Test]
        public void TC_011_Login_Success_With_Valid_Credentials()
        {
            // Gọi method từ Page
            loginPage.Login("john", "demo");

            // Kiểm tra đăng nhập thành công
            Assert.IsTrue(loginPage.IsLogoutButtonDisplayed(), "Đăng nhập thất bại, không thấy nút Logout!");
        }

        [Test]
        [TestCase("wronguser", "demo", "The username and password could not be verified.")]
        [TestCase("john", "wrongpass", "The username and password could not be verified.")]
        [TestCase("", "demo", "Please enter a username and password.")]
        public void Verify_Login_Failures(string user, string pass, string expectedError)
        {
            loginPage.Login(user, pass);

            string actualError = loginPage.GetErrorMessage();
            Assert.AreEqual(expectedError, actualError, "Thông báo lỗi hiển thị không đúng!");
        }
    }
}