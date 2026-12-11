CONTACT MANAGEMENT SYSTEM — TESTING PACKAGE

Contents
- Test_Plan.docx
- Test_Scenarios.xlsx
- Test_Cases.xlsx
- Bug_Report_Template.xlsx
- Test_Execution_Report.xlsx

Source-based notes
- Application: F# / .NET 8 / Windows Forms.
- Contact data is an F# record (Id, Name, Phone, Email).
- Contact collection is an immutable Map<int, Contact>.
- Email is optional; name and phone are required.
- Name search is trimmed, case-insensitive, and substring-based.
- Phone search compares digits-only substrings.
- Combined search returns the intersection of name and phone matches.
- Contacts are held in memory in MainForm; no persistence implementation was found.
- Existing xUnit test project is only a scaffold: ContactTests.fs and ContactOperationsTests.fs contain no test methods.
- All detailed test cases are marked Not Executed. No actual execution was performed.
- UI cases are manual because no UI automation framework is included.
