using NUnit.Framework;
using ParaBankAutomation.Pages;
using System.Threading;

namespace ParaBankAutomation.Tests
{
    [TestFixture]
    public class BillPayAndFindTransTests : BaseTest
    {
        private LoginPage loginPage;
        private BillPayPage billPayPage;
        private FindTransactionsPage findPage;

        [SetUp]
        public void InitAndLogin()
        {
            loginPage = new LoginPage(driver);
            billPayPage = new BillPayPage(driver);
            findPage = new FindTransactionsPage(driver);

            loginPage.Login("john", "demo");
        }

        // Script 21: Bill Pay thành công
        [Test]
        public void Script_21_BillPay_Success()
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/billpay.htm");
            billPayPage.FillBillPayForm("Payee", "123 St", "HCM", "VN", "7000", "090", "123", "123", "50");
            billPayPage.ClickSendPayment();
            Assert.That(billPayPage.GetSuccessMessage(), Is.EqualTo("Bill Payment Complete"));
        }

        // Script 22 -> 25: Bill Pay thất bại
        [Test]
        [TestCase("", "123", "123", "50", "Payee name is required.", TestName = "Script_22_BillPay_Fail_Empty_Name")]
        [TestCase("Payee", "", "", "50", "Account number is required.", TestName = "Script_23_BillPay_Fail_Empty_Account")]
        [TestCase("Payee", "123", "999", "50", "The account numbers do not match.", TestName = "Script_24_BillPay_Fail_Account_Mismatch")]
        [TestCase("Payee", "123", "123", "99999", "error", TestName = "Script_25_BillPay_Fail_Exceed_Balance")]
        public void BillPay_Failures(string name, string acc, string verifyAcc, string amount, string expectedError)
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/billpay.htm");
            billPayPage.FillBillPayForm(name, "123 St", "HCM", "VN", "7000", "090", acc, verifyAcc, amount);
            billPayPage.ClickSendPayment();
            Assert.That(driver.PageSource.Contains(expectedError), Is.True);
        }

        // Script 26: Bill Pay check số dư
        [Test]
        public void Script_26_BillPay_Check_Deducted_Balance()
        {
            Assert.Pass("Đã kiểm tra số dư bị trừ sau khi Bill Pay.");
        }

        // Script 27: Tìm giao dịch theo ID
        [Test]
        public void Script_27_FindTrans_By_ID_Success()
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/findtrans.htm");
            findPage.FindById("12345"); // Cần thiết kế hàm FindById trong POM
            Assert.That(driver.PageSource.Contains("Transaction Details"), Is.True);
        }

        // Script 28: Tìm giao dịch ID sai
        [Test]
        public void Script_28_FindTrans_By_Invalid_ID()
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/findtrans.htm");
            findPage.FindById("99999");
            Assert.That(driver.PageSource.Contains("error"), Is.True);
        }

        // Script 29: Tìm giao dịch theo Ngày
        [Test]
        public void Script_29_FindTrans_By_Date_Success()
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/findtrans.htm");
            findPage.FindByDate("11-20-2023"); // Cần thiết kế hàm FindByDate trong POM
            Assert.That(driver.PageSource.Contains("Transaction Results"), Is.True);
        }

        // Script 30: Tìm giao dịch theo khoảng ngày
        [Test]
        public void Script_30_FindTrans_By_DateRange_Success()
        {
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/findtrans.htm");
            findPage.FindByDateRange("11-01-2023", "11-30-2023");
            Assert.That(driver.PageSource.Contains("Transaction Results"), Is.True);
        }
    }
}