using EmployeeManagement.Infrastructure.Persistence;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using iText.Kernel.Pdf;
using iText.Layout;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        // ---------------- EMPLOYEES EXCEL ----------------
        [HttpGet("employees/excel")]
        public IActionResult EmployeesExcel()
        {
            var employees = _context.Employees.ToList();

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Employees");

            ws.Cells[1, 1].Value = "Employee Code";
            ws.Cells[1, 2].Value = "Name";
            ws.Cells[1, 3].Value = "Email";
            ws.Cells[1, 4].Value = "Phone";
            ws.Cells[1, 5].Value = "Designation";
            ws.Cells[1, 6].Value = "Salary";

            int row = 2;

            foreach (var e in employees)
            {
                ws.Cells[row, 1].Value = e.EmployeeCode;
                ws.Cells[row, 2].Value = $"{e.FirstName} {e.LastName}";
                ws.Cells[row, 3].Value = e.Email;
                ws.Cells[row, 4].Value = e.Phone;
                ws.Cells[row, 5].Value = e.Designation;
                ws.Cells[row, 6].Value = e.Salary;
                row++;
            }

            var bytes = package.GetAsByteArray();

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "employees.xlsx");
        }

        // ---------------- EMPLOYEES PDF ----------------
        [HttpGet("employees/pdf")]
        public IActionResult EmployeesPdf()
        {
            var employees = _context.Employees.ToList();

            using var stream = new MemoryStream();
            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            document.Add(new Paragraph("Employee Report")
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(18));

            var table = new Table(5);

            table.AddHeaderCell("Employee Code");
            table.AddHeaderCell("Name");
            table.AddHeaderCell("Email");
            table.AddHeaderCell("Phone");
            table.AddHeaderCell("Designation");

            foreach (var e in employees)
            {
                table.AddCell(e.EmployeeCode);
                table.AddCell($"{e.FirstName} {e.LastName}");
                table.AddCell(e.Email);
                table.AddCell(e.Phone);
                table.AddCell(e.Designation);
            }

            document.Add(table);
            document.Close();

            return File(stream.ToArray(), "application/pdf", "employees.pdf");
        }

        // ---------------- ATTENDANCE EXCEL ----------------
        [HttpGet("attendance/excel")]
        public IActionResult AttendanceExcel()
        {
            var attendance = _context.Attendances.ToList();

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Attendance");

            ws.Cells[1, 1].Value = "Employee Id";
            ws.Cells[1, 2].Value = "Date";
            ws.Cells[1, 3].Value = "Check In";
            ws.Cells[1, 4].Value = "Check Out";
            ws.Cells[1, 5].Value = "Status";

            int row = 2;

            foreach (var a in attendance)
            {
                ws.Cells[row, 1].Value = a.EmployeeId;
                ws.Cells[row, 2].Value = a.AttendanceDate.ToString("yyyy-MM-dd");
                ws.Cells[row, 3].Value = a.CheckInTime?.ToString();
                ws.Cells[row, 4].Value = a.CheckOutTime?.ToString();
                ws.Cells[row, 5].Value = a.Status;
                row++;
            }

            var bytes = package.GetAsByteArray();

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "attendance.xlsx");
        }

        // ---------------- ATTENDANCE PDF ----------------
        [HttpGet("attendance/pdf")]
        public IActionResult AttendancePdf()
        {
            var attendance = _context.Attendances.ToList();

            using var stream = new MemoryStream();
            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            document.Add(new Paragraph("Attendance Report")
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(18));

            var table = new Table(5);

            table.AddHeaderCell("Employee Id");
            table.AddHeaderCell("Date");
            table.AddHeaderCell("Check In");
            table.AddHeaderCell("Check Out");
            table.AddHeaderCell("Status");

            foreach (var a in attendance)
            {
                table.AddCell(a.EmployeeId.ToString());
                table.AddCell(a.AttendanceDate.ToString("yyyy-MM-dd"));
                table.AddCell(a.CheckInTime?.ToString());
                table.AddCell(a.CheckOutTime?.ToString());
                table.AddCell(a.Status);
            }

            document.Add(table);
            document.Close();

            return File(stream.ToArray(), "application/pdf", "attendance.pdf");
        }
    }
}
