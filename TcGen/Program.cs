using ClosedXML.Excel;

var outputPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "TestCase.xlsx"));
using var wb = new XLWorkbook();
var ws = wb.Worksheets.Add("TestCases");

string[] headers =
{
    "No.", "Requirement ID", "Test Case ID", "Test Objective", "Pre-conditions",
    "Step #", "Step Action", "Test Data", "Expected Result", "Notes"
};

for (int i = 0; i < headers.Length; i++)
{
    ws.Cell(1, i + 1).Value = headers[i];
}

var rows = new List<string[]>();

void Add(int no, string req, string tc, string objective, string pre, string stepAction, string data, string expected, string notes = "Auto")
{
    rows.Add(new[]
    {
        no.ToString(), req, tc, objective, pre, "1", stepAction, data, expected, notes
    });
}

// 1-10: Login/Register
Add(1, "REQ-AUTH-01", "TC_001", "Login success with valid account", "User exists", "Login from home page", "john / demo", "Log Out link is visible");
Add(2, "REQ-AUTH-02", "TC_002", "Login fails with invalid username", "Home page opened", "Submit login form", "wronguser / demo", "The username and password could not be verified.");
Add(3, "REQ-AUTH-03", "TC_003", "Login fails with invalid password", "Home page opened", "Submit login form", "john / wrongpass", "The username and password could not be verified.");
Add(4, "REQ-AUTH-04", "TC_004", "Login fails with empty username", "Home page opened", "Submit login form", "/ demo", "Please enter a username and password.");
Add(5, "REQ-AUTH-05", "TC_005", "Logout after successful login", "User logged in", "Click Log Out", "john / demo", "User returns to index.htm");
Add(6, "REQ-REG-01", "TC_006", "Register new user successfully", "Register page opened", "Fill and submit register form", "Test, User, 123 St, HCM, VN, 7000, 123, userauto, pwd, pwd", "Your account was created successfully. You are now logged in.");
Add(7, "REQ-REG-02", "TC_007", "Register fails when first name empty", "Register page opened", "Submit register form", "First Name: rỗng", "First name is required.");
Add(8, "REQ-REG-03", "TC_008", "Register fails when password mismatch", "Register page opened", "Submit register form", "Pass: 123, Confirm: 456", "Passwords did not match.");
Add(9, "REQ-AUTH-06", "TC_009", "Account overview table visible", "Valid account exists", "Login and open account overview", "john / demo", "Account table is displayed");
Add(10, "REQ-AUTH-07", "TC_010", "Total balance displays value", "Valid account exists", "Login and open account overview", "john / demo", "Total balance is not empty");

// 11-20: Transfer/Open account
Add(11, "REQ-TRF-01", "TC_011", "Transfer funds success", "User logged in", "Transfer between accounts", "john / demo, amount=10", "Transfer Complete!");
Add(12, "REQ-TRF-02", "TC_012", "Transfer fails with zero amount", "User logged in", "Submit transfer", "john / demo, amount=0", "error");
Add(13, "REQ-TRF-03", "TC_013", "Transfer fails with negative amount", "User logged in", "Submit transfer", "john / demo, amount=-50", "error");
Add(14, "REQ-TRF-04", "TC_014", "Transfer fails with non-numeric amount", "User logged in", "Submit transfer", "john / demo, amount=abc", "error");
Add(15, "REQ-TRF-05", "TC_015", "Transfer fails with huge amount", "User logged in", "Submit transfer", "john / demo, amount=99999", "error");
Add(16, "REQ-TRF-SP01", "TC_016", "SPECIAL: Transfer minimal decimal amount", "User logged in", "Transfer boundary amount", "john / demo, amount=0.01", "Transfer Complete!", "Special-Boundary");
Add(17, "REQ-TRF-SP02", "TC_017", "SPECIAL: Transfer precise decimal amount", "User logged in", "Transfer decimal amount", "john / demo, amount=1.23", "Transfer Complete!", "Special-Boundary");
Add(18, "REQ-OPEN-01", "TC_018", "Open Checking account success", "User logged in", "Open new account", "john / demo, type=Checking", "Account Opened!");
Add(19, "REQ-OPEN-02", "TC_019", "Open Savings account success", "User logged in", "Open new account", "john / demo, type=Savings", "Account Opened!");
Add(20, "REQ-OPEN-SP01", "TC_020", "SPECIAL: Attempt open account under constrained funds scenario", "User logged in", "Open account and observe behavior", "john / demo, type=Checking", "Account Opened! hoặc thông báo không đủ tiền", "Special-Exploratory");

// 21-30: Bill pay / find transactions
Add(21, "REQ-BILL-01", "TC_021", "Bill pay success", "User logged in", "Submit bill pay", "john / demo, Payee, 123 St, HCM, VN, 7000, 090, 12345, 12345, 5", "Bill Payment Complete");
Add(22, "REQ-BILL-02", "TC_022", "Bill pay fails empty payee", "User logged in", "Submit bill pay", "name=rỗng, acc=123, verify=123, amount=50", "Payee name is required.");
Add(23, "REQ-BILL-03", "TC_023", "Bill pay fails empty account", "User logged in", "Submit bill pay", "name=Payee, acc=rỗng, verify=rỗng, amount=50", "Account number is required.");
Add(24, "REQ-BILL-04", "TC_024", "Bill pay fails account mismatch", "User logged in", "Submit bill pay", "name=Payee, acc=123, verify=999, amount=50", "The account numbers do not match.");
Add(25, "REQ-BILL-05", "TC_025", "Bill pay fails excessive amount", "User logged in", "Submit bill pay", "name=Payee, acc=123, verify=123, amount=99999", "error");
Add(26, "REQ-BILL-SP01", "TC_026", "SPECIAL: Bill pay with minimal decimal amount", "User logged in", "Submit bill pay with boundary amount", "john / demo, amount=0.01", "Bill Payment Complete", "Special-Boundary");
Add(27, "REQ-FIND-01", "TC_027", "Find transaction by ID", "User logged in", "Find by transaction id", "john / demo, id=12345", "Transaction Results");
Add(28, "REQ-FIND-02", "TC_028", "Find transaction by invalid ID", "User logged in", "Find by transaction id", "john / demo, id=999999999", "error");
Add(29, "REQ-FIND-03", "TC_029", "Find transaction by date", "User logged in", "Find by date", "john / demo, date=TODAY", "Transaction Results");
Add(30, "REQ-FIND-04", "TC_030", "Find transaction by date range", "User logged in", "Find by date range", "john / demo, from=YESTERDAY, to=TOMORROW", "Transaction Results");

// 31-60: Website smoke/navigation/content checks
Add(31, "REQ-SMOKE-01", "TC_031", "Home page loads successfully", "None", "Open home page", "url=https://parabank.parasoft.com/parabank/index.htm", "Customer Login section is visible");
Add(32, "REQ-SMOKE-02", "TC_032", "Username input visible", "Home page opened", "Inspect login panel", "locator=name:username", "Username textbox exists");
Add(33, "REQ-SMOKE-03", "TC_033", "Password input visible", "Home page opened", "Inspect login panel", "locator=name:password", "Password textbox exists");
Add(34, "REQ-SMOKE-04", "TC_034", "Register link opens register page", "Home page opened", "Click Register", "linkText=Register", "URL contains register.htm");
Add(35, "REQ-SMOKE-05", "TC_035", "Forgot login info opens lookup page", "Home page opened", "Click Forgot login info", "linkText=Forgot login info?", "Lookup page is displayed");
Add(36, "REQ-NAV-01", "TC_036", "Top nav Home works", "Any page", "Click Home", "linkText=Home", "Home page loads");
Add(37, "REQ-NAV-02", "TC_037", "Top nav About Us works", "Any page", "Click About Us", "linkText=About Us", "About page loads");
Add(38, "REQ-NAV-03", "TC_038", "Top nav Contact Us works", "Any page", "Click Contact Us", "linkText=Contact Us", "Contact page loads");
Add(39, "REQ-NAV-04", "TC_039", "Admin Page link accessible", "Any page", "Click Admin Page", "linkText=Admin Page", "Admin page loads");
Add(40, "REQ-NAV-05", "TC_040", "Logo click returns home", "Any page", "Click ParaBank logo", "css=#topPanel .logo", "Home page loads");
Add(41, "REQ-CONTENT-01", "TC_041", "ATM Services text visible", "Home page opened", "Check services list", "assertText=ATM Services", "ATM Services is displayed");
Add(42, "REQ-CONTENT-02", "TC_042", "Withdraw Funds text visible", "Home page opened", "Check services list", "assertText=Withdraw Funds", "Withdraw Funds is displayed");
Add(43, "REQ-CONTENT-03", "TC_043", "Transfer Funds text visible", "Home page opened", "Check services list", "assertText=Transfer Funds", "Transfer Funds is displayed");
Add(44, "REQ-CONTENT-04", "TC_044", "Check Balances text visible", "Home page opened", "Check services list", "assertText=Check Balances", "Check Balances is displayed");
Add(45, "REQ-CONTENT-05", "TC_045", "Make Deposits text visible", "Home page opened", "Check services list", "assertText=Make Deposits", "Make Deposits is displayed");
Add(46, "REQ-CONTENT-06", "TC_046", "Bill Pay text visible", "Home page opened", "Check services list", "assertText=Bill Pay", "Bill Pay is displayed");
Add(47, "REQ-CONTENT-07", "TC_047", "Account History text visible", "Home page opened", "Check services list", "assertText=Account History", "Account History is displayed");
Add(48, "REQ-NEWS-01", "TC_048", "Latest News section visible", "Home page opened", "Scroll to news panel", "assertText=Latest News", "Latest News title is visible");
Add(49, "REQ-NEWS-02", "TC_049", "News item 'ParaBank Is Now Re-Opened' visible", "Home page opened", "Check latest news entries", "assertText=ParaBank Is Now Re-Opened", "News item text is visible");
Add(50, "REQ-NEWS-03", "TC_050", "News item 'New! Online Bill Pay' visible", "Home page opened", "Check latest news entries", "assertText=New! Online Bill Pay", "News item text is visible");
Add(51, "REQ-FOOTER-01", "TC_051", "Footer Home link visible", "Home page opened", "Check footer links", "footerLink=Home", "Home link is visible");
Add(52, "REQ-FOOTER-02", "TC_052", "Footer Services link visible", "Home page opened", "Check footer links", "footerLink=Services", "Services link is visible");
Add(53, "REQ-FOOTER-03", "TC_053", "Footer Products link visible", "Home page opened", "Check footer links", "footerLink=Products", "Products link is visible");
Add(54, "REQ-FOOTER-04", "TC_054", "Footer Locations link visible", "Home page opened", "Check footer links", "footerLink=Locations", "Locations link is visible");
Add(55, "REQ-FOOTER-05", "TC_055", "Footer Forum link visible", "Home page opened", "Check footer links", "footerLink=Forum", "Forum link is visible");
Add(56, "REQ-FOOTER-06", "TC_056", "Footer Site Map link visible", "Home page opened", "Check footer links", "footerLink=Site Map", "Site Map link is visible");
Add(57, "REQ-FOOTER-07", "TC_057", "Footer Contact Us link visible", "Home page opened", "Check footer links", "footerLink=Contact Us", "Contact Us link is visible");
Add(58, "REQ-UI-SP01", "TC_058", "SPECIAL FAIL: Title negative check", "Home page opened", "Read browser title", "titleKeyword=ParaBank-INVALID", "Title contains ParaBank-INVALID", "Special-ExpectedFail");
Add(59, "REQ-UI-SP02", "TC_059", "SPECIAL FAIL: Login heading negative check", "Home page opened", "Inspect login panel heading", "assertText=Customer Login XYZ", "Customer Login XYZ is visible", "Special-ExpectedFail");
Add(60, "REQ-UI-SP03", "TC_060", "SPECIAL FAIL: Slogan negative check", "Home page opened", "Check hero text", "assertText=Experience the difference 2026", "Experience the difference 2026 is visible", "Special-ExpectedFail");

for (int r = 0; r < rows.Count; r++)
{
    for (int c = 0; c < headers.Length; c++)
    {
        ws.Cell(r + 2, c + 1).Value = rows[r][c];
    }
}

var used = ws.Range(1, 1, rows.Count + 1, headers.Length);
used.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
used.Style.Alignment.WrapText = true;
ws.Row(1).Style.Font.Bold = true;
ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightGreen;
ws.Columns().AdjustToContents();

try
{
    wb.SaveAs(outputPath);
    Console.WriteLine($"Generated: {outputPath}");
}
catch (IOException)
{
    string fallbackPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", $"TestCase_60_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"));
    wb.SaveAs(fallbackPath);
    Console.WriteLine($"Generated (fallback): {fallbackPath}");
}
