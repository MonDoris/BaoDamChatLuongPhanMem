using ClosedXML.Excel;
using NUnit.Framework;

namespace ParaBankAutomation.Utilities
{
    public class ExcelTestCase
    {
        public string ScriptKey { get; set; } = string.Empty;
        public string Run { get; set; } = "Y";
        public string RawTestData { get; set; } = string.Empty;
        public string Param1 { get; set; } = string.Empty;
        public string Param2 { get; set; } = string.Empty;
        public string Param3 { get; set; } = string.Empty;
        public string Param4 { get; set; } = string.Empty;
        public string Param5 { get; set; } = string.Empty;
        public string Param6 { get; set; } = string.Empty;
        public string Param7 { get; set; } = string.Empty;
        public string Param8 { get; set; } = string.Empty;
        public string Expected { get; set; } = string.Empty;
    }

    public static class ExcelTestCaseReader
    {
        public static IEnumerable<TestCaseData> GetTestCases()
        {
            string? filePath = ResolveTestCasePath();
            if (string.IsNullOrWhiteSpace(filePath))
            {
                yield return new TestCaseData(new ExcelTestCase
                {
                    ScriptKey = "__MISSING_TESTCASE_FILE__",
                    Expected = "Không tìm thấy TestCase.xlsx"
                }).SetName("Missing_TestCase_xlsx");
                yield break;
            }

            string readablePath = CreateReadableTempCopy(filePath);
            using var workbook = new XLWorkbook(readablePath);
            var sheet = workbook.TryGetWorksheet("TestCases", out IXLWorksheet? namedSheet)
                ? namedSheet
                : workbook.Worksheets.First();

            int firstRow = sheet.FirstRowUsed()?.RowNumber() ?? 1;
            int lastRow = sheet.LastRowUsed()?.RowNumber() ?? 1;
            int lastCol = sheet.LastColumnUsed()?.ColumnNumber() ?? 1;

            int headerRow = DetectHeaderRow(sheet, firstRow, Math.Min(lastRow, firstRow + 20), lastCol);
            Dictionary<string, int> headerMap = BuildHeaderMap(sheet, headerRow, lastCol);

            int scriptCol = GetColumn(headerMap, "scriptkey", "script", "testcase", "testcaseid", "testname", "tcid") ?? 1;
            int? runCol = GetColumn(headerMap, "run", "runmode", "execute", "isrun", "active");
            int? testDataCol = GetColumn(headerMap, "testdata", "data", "input", "testinput");
            int? expectedCol = GetColumn(headerMap, "expected", "expectedresult", "result", "verify");

            bool yieldedAny = false;
            for (int row = headerRow + 1; row <= lastRow; row++)
            {
                string scriptKey = GetCell(sheet, row, scriptCol);
                if (string.IsNullOrWhiteSpace(scriptKey))
                {
                    continue;
                }

                string runValue = runCol.HasValue ? GetCell(sheet, row, runCol.Value, "Y") : "Y";
                string expectedValue = expectedCol.HasValue ? GetCell(sheet, row, expectedCol.Value) : string.Empty;
                string rawTestData = testDataCol.HasValue ? GetCell(sheet, row, testDataCol.Value) : string.Empty;

                List<string> dynamicParams = new List<string>();
                for (int col = 1; col <= lastCol; col++)
                {
                    if (col == scriptCol ||
                        (runCol.HasValue && col == runCol.Value) ||
                        (expectedCol.HasValue && col == expectedCol.Value) ||
                        (testDataCol.HasValue && col == testDataCol.Value))
                    {
                        continue;
                    }

                    dynamicParams.Add(GetCell(sheet, row, col));
                }

                List<string> parsedTestDataParams = ParseRawTestData(rawTestData);
                if (parsedTestDataParams.Count > 0)
                {
                    dynamicParams = parsedTestDataParams;
                }

                var tc = new ExcelTestCase
                {
                    ScriptKey = scriptKey,
                    Run = runValue,
                    RawTestData = rawTestData,
                    Param1 = GetParam(dynamicParams, 0),
                    Param2 = GetParam(dynamicParams, 1),
                    Param3 = GetParam(dynamicParams, 2),
                    Param4 = GetParam(dynamicParams, 3),
                    Param5 = GetParam(dynamicParams, 4),
                    Param6 = GetParam(dynamicParams, 5),
                    Param7 = GetParam(dynamicParams, 6),
                    Param8 = GetParam(dynamicParams, 7),
                    Expected = expectedValue
                };

                if (!tc.Run.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                yieldedAny = true;
                yield return new TestCaseData(tc).SetName(tc.ScriptKey);
            }

            if (!yieldedAny)
            {
                yield return new TestCaseData(new ExcelTestCase
                {
                    ScriptKey = "__NO_ACTIVE_TESTCASE__",
                    Expected = "Không có dòng test hợp lệ trong TestCase.xlsx (không parse được ScriptKey/Run hoặc không có dòng Run=Y)."
                }).SetName("No_Active_TestCase_Row");
            }
        }

        private static int DetectHeaderRow(IXLWorksheet sheet, int startRow, int endRow, int lastCol)
        {
            for (int row = startRow; row <= endRow; row++)
            {
                for (int col = 1; col <= lastCol; col++)
                {
                    string normalized = NormalizeHeader(sheet.Cell(row, col).GetString());
                    if (normalized.Contains("script") || normalized.Contains("testcase") || normalized.Contains("tcid"))
                    {
                        return row;
                    }
                }
            }

            return startRow;
        }

        private static Dictionary<string, int> BuildHeaderMap(IXLWorksheet sheet, int headerRow, int lastCol)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int col = 1; col <= lastCol; col++)
            {
                string key = NormalizeHeader(sheet.Cell(headerRow, col).GetString());
                if (!string.IsNullOrWhiteSpace(key) && !map.ContainsKey(key))
                {
                    map[key] = col;
                }
            }

            return map;
        }

        private static int? GetColumn(Dictionary<string, int> map, params string[] aliases)
        {
            foreach (string alias in aliases)
            {
                string key = NormalizeHeader(alias);
                foreach (var item in map)
                {
                    if (item.Key == key || item.Key.Contains(key))
                    {
                        return item.Value;
                    }
                }
            }

            return null;
        }

        private static string NormalizeHeader(string value)
        {
            return new string(value
                .Trim()
                .ToLowerInvariant()
                .Where(c => char.IsLetterOrDigit(c))
                .ToArray());
        }

        private static string GetParam(List<string> values, int index)
        {
            return index < values.Count ? values[index] : string.Empty;
        }

        private static List<string> ParseRawTestData(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return new List<string>();
            }

            string value = raw.Trim();
            if (value == "-" || value.Equals("n/a", StringComparison.OrdinalIgnoreCase))
            {
                return new List<string>();
            }

            // Normalize common localized keyword for empty field.
            value = value.Replace("rỗng", "", StringComparison.OrdinalIgnoreCase);

            // Key-value style: "Pass: 123, Confirm: 456" or "First Name: ..."
            if (value.Contains(':'))
            {
                var keyed = value
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .Select(part => part.Contains(':') ? part.Split(':', 2)[1].Trim() : part.Trim())
                    .Where(part => !string.IsNullOrWhiteSpace(part))
                    .ToList();
                if (keyed.Count > 0)
                {
                    return keyed;
                }
            }

            // Login style: "john / demo"
            if (value.Contains('/'))
            {
                var slashParts = value
                    .Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .ToList();
                if (slashParts.Count > 0)
                {
                    return slashParts;
                }
            }

            // Register or generic CSV style.
            return value
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .ToList();
        }

        private static string GetCell(IXLWorksheet sheet, int row, int col, string defaultValue = "")
        {
            string value = sheet.Cell(row, col).GetString().Trim();
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }

        private static string? ResolveTestCasePath()
        {
            string projectDir = ExcelReporter.GetArtifactDirectory(string.Empty);
            string suiteRoot = Path.GetFullPath(Path.Combine(projectDir, ".."));

            string? generated60 = Directory.Exists(suiteRoot)
                ? Directory.GetFiles(suiteRoot, "TestCase_60_*.xlsx")
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault()
                : null;

            string[] candidates =
            {
                generated60 ?? string.Empty,
                Path.Combine(projectDir, "TestCase.xlsx"),
                Path.Combine(projectDir, "..", "TestCase.xlsx"),
                Path.Combine(projectDir, "..", "..", "TestCase.xlsx"),
                Path.Combine(projectDir, "..", "..", "..", "TestCase.xlsx")
            };

            foreach (string candidate in candidates)
            {
                string fullPath = Path.GetFullPath(candidate);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            return null;
        }

        private static string CreateReadableTempCopy(string sourcePath)
        {
            try
            {
                string tempPath = Path.Combine(Path.GetTempPath(), $"TestCase_{Guid.NewGuid():N}.xlsx");
                using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var destination = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                source.CopyTo(destination);
                return tempPath;
            }
            catch (IOException)
            {
                // Fallback to original path; caller will receive the original exception if still locked.
                return sourcePath;
            }
        }
    }
}
