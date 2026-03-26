using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using ParaBankAutomation.Utilities;
using System;
using System.Diagnostics; // 1. THÊM THƯ VIỆN NÀY ĐỂ DÙNG ĐỒNG HỒ BẤM GIỜ

namespace ParaBankAutomation.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        private static int testCount = 0;

        // 2. KHAI BÁO BIẾN ĐỒNG HỒ
        private Stopwatch stopwatch;

        [SetUp]
        public void Setup()
        {
            // 3. BẬT ĐỒNG HỒ BẤM GIỜ KHI BẮT ĐẦU TEST
            stopwatch = new Stopwatch();
            stopwatch.Start();

            driver = DriverFactory.InitDriver();
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
            TestContext.Progress.WriteLine($"Report sẽ được lưu tại: {ExcelReporter.ReportPath}");
        }

        [TearDown]
        public void Teardown()
        {
            if (driver != null)
            {
                // 4. DỪNG ĐỒNG HỒ SAU KHI TEST XONG
                stopwatch.Stop();

                testCount++;

                string testName = TestContext.CurrentContext.Test.Name;
                string status = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed ? "Failed" : "Passed";

                // 5. LẤY SỐ GIÂY TỪ ĐỒNG HỒ (LỖI GẠCH ĐỎ ĐÃ ĐƯỢC FIX Ở ĐÂY)
                string duration = (stopwatch.ElapsedMilliseconds / 1000.0).ToString("0.00") + "s";

                string noteOrScreenshotPath = "";

                if (status == "Failed")
                {
                    noteOrScreenshotPath = CaptureScreenshot();
                }

                // Ghi kết quả ra Excel
                ExcelReporter.WriteResult(testCount, testName, status, duration, noteOrScreenshotPath);
                TestContext.Progress.WriteLine($"Đã ghi kết quả test vào report: {ExcelReporter.ReportPath}");

                driver.Quit();
                driver.Dispose();
            }
        }

        private string CaptureScreenshot()
        {
            try
            {
                string testName = TestContext.CurrentContext.Test.Name;
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string fileName = $"{testName}_{timestamp}.png";

                string screenshotDir = ExcelReporter.GetArtifactDirectory("Screenshots");

                if (!Directory.Exists(screenshotDir))
                {
                    Directory.CreateDirectory(screenshotDir);
                }

                string fullPath = Path.Combine(screenshotDir, fileName);

                ITakesScreenshot screenshotDriver = driver as ITakesScreenshot
                    ?? throw new InvalidOperationException("Driver hiện tại không hỗ trợ chụp ảnh.");
                Screenshot screenshot = screenshotDriver.GetScreenshot();
                screenshot.SaveAsFile(fullPath);

                return fullPath;
            }
            catch (Exception e)
            {
                return $"Lỗi chụp ảnh: {e.Message}";
            }
        }
    }
}