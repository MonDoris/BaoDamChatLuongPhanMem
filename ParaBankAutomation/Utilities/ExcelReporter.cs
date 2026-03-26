using ClosedXML.Excel;
using System;
using System.IO;

namespace ParaBankAutomation.Utilities
{
    public static class ExcelReporter
    {
        private static readonly string filePath;
        private static readonly object fileLock = new object();

        public static string ReportPath => filePath;

        static ExcelReporter()
        {
            string projectDirectory = ResolveProjectDirectory();
            string reportDir = Path.Combine(projectDirectory, "Reports");

            if (!Directory.Exists(reportDir))
            {
                Directory.CreateDirectory(reportDir);
            }

            filePath = Path.Combine(reportDir, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Test Results");
                worksheet.Cell(1, 1).Value = "STT";
                worksheet.Cell(1, 2).Value = "Tên kịch bản (Test Name)";
                worksheet.Cell(1, 3).Value = "Kết quả";
                worksheet.Cell(1, 4).Value = "Thời gian chạy";
                worksheet.Cell(1, 5).Value = "Đường dẫn ảnh lỗi";

                var header = worksheet.Range("A1:E1");
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.Yellow;

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }
        }

        public static void WriteResult(int stt, string testName, string status, string duration, string note)
        {
            lock (fileLock)
            {
                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    int lastUsedRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
                    int newRow = lastUsedRow + 1;

                    worksheet.Cell(newRow, 1).Value = stt;
                    worksheet.Cell(newRow, 2).Value = testName;
                    worksheet.Cell(newRow, 3).Value = status;
                    worksheet.Cell(newRow, 4).Value = duration;
                    worksheet.Cell(newRow, 5).Value = note;

                    if (status == "Passed")
                    {
                        worksheet.Cell(newRow, 3).Style.Font.FontColor = XLColor.Green;
                        worksheet.Cell(newRow, 3).Style.Font.Bold = true;
                    }
                    else
                    {
                        worksheet.Cell(newRow, 3).Style.Font.FontColor = XLColor.Red;
                        worksheet.Cell(newRow, 3).Style.Font.Bold = true;
                    }

                    worksheet.Columns().AdjustToContents();
                    workbook.Save();
                }
            }
        }

        public static string GetArtifactDirectory(string folderName)
        {
            return Path.Combine(ResolveProjectDirectory(), folderName);
        }

        private static string ResolveProjectDirectory()
        {
            DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);

            while (current != null)
            {
                if (current.GetFiles("*.csproj").Length > 0)
                {
                    return current.FullName;
                }

                current = current.Parent;
            }

            return Directory.GetCurrentDirectory();
        }
    }
}