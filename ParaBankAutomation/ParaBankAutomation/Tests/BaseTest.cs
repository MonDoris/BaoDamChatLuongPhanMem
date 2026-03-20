using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using ParaBankAutomation.Utilities;
using System;
using System.IO;

namespace ParaBankAutomation.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
        }

        [TearDown]
        public void Teardown()
        {
            if (driver != null)
            {
                // 1. Hook của NUnit: Kiểm tra xem Test Case vừa chạy có trạng thái là FAILED hay không
                if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                {
                    CaptureScreenshot(); // Gọi hàm chụp ảnh
                }

                // 2. Dọn dẹp trình duyệt
                driver.Quit();
                driver.Dispose();
            }
        }

        // Hàm xử lý logic chụp và lưu ảnh
        private void CaptureScreenshot()
        {
            try
            {
                // Lấy tên của Test Case đang bị lỗi
                string testName = TestContext.CurrentContext.Test.Name;

                // Tạo tên file có chứa thời gian (để các lần chạy sau không ghi đè lên ảnh cũ)
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string fileName = $"{testName}_{timestamp}.png";

                // Xác định đường dẫn lưu file: Tự động tạo thư mục "Screenshots" ngang hàng với thư mục bin
                string workingDirectory = Environment.CurrentDirectory;
                string projectDirectory = Directory.GetParent(workingDirectory).Parent.Parent.FullName;
                string screenshotDir = Path.Combine(projectDirectory, "Screenshots");

                // Nếu thư mục chưa tồn tại thì tạo mới
                if (!Directory.Exists(screenshotDir))
                {
                    Directory.CreateDirectory(screenshotDir);
                }

                string fullPath = Path.Combine(screenshotDir, fileName);

                // Ép kiểu IWebDriver sang ITakesScreenshot của Selenium để thực hiện chụp ảnh
                ITakesScreenshot screenshotDriver = driver as ITakesScreenshot;
                Screenshot screenshot = screenshotDriver.GetScreenshot();

                // Lưu file ảnh
                screenshot.SaveAsFile(fullPath);

                // Ghi log đường dẫn file ảnh ra màn hình Test Explorer của Visual Studio để bạn dễ tìm
                TestContext.WriteLine($"Test FAILED! Ảnh chụp màn hình đã được lưu tại: {fullPath}");
            }
            catch (Exception e)
            {
                TestContext.WriteLine($"Không thể chụp ảnh màn hình. Lỗi: {e.Message}");
            }
        }
    }
}