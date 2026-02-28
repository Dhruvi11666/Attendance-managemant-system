using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AttendanceSystem.Data;

namespace AttendanceSystem.Services;

public class ReportPdfService : IReportPdfService
{
    private readonly ApplicationDbContext _db;

    public ReportPdfService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<byte[]> GenerateMonthlyAttendancePdfAsync(int year, int month)
    {
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        var list = await _db.Attendances
            .Include(a => a.Employee)
            .Where(a => a.Date >= start && a.Date <= end)
            .OrderBy(a => a.Employee!.FullName).ThenBy(a => a.Date)
            .ToListAsync();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9));
                page.Header()
                    .Text("Monthly Attendance Report - " + start.ToString("MMMM yyyy"))
                    .SemiBold().FontSize(14).FontColor(Colors.Blue.Medium);
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(def =>
                    {
                        def.ConstantColumn(120);
                        def.ConstantColumn(70);
                        def.ConstantColumn(60);
                        def.ConstantColumn(60);
                        def.ConstantColumn(50);
                    });
                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Employee").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Date").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Check In").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Check Out").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Method").SemiBold();
                    });
                    foreach (var a in list)
                    {
                        table.Cell().Padding(4).Text(a.Employee?.FullName ?? "-");
                        table.Cell().Padding(4).Text(a.Date.ToString("dd-MMM-yyyy"));
                        table.Cell().Padding(4).Text(a.CheckInTime?.ToString(@"hh\:mm") ?? "-");
                        table.Cell().Padding(4).Text(a.CheckOutTime?.ToString(@"hh\:mm") ?? "-");
                        table.Cell().Padding(4).Text(a.CheckInMethod ?? "-");
                    }
                });
            });
        });
        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateMonthlySalaryPdfAsync(int year, int month)
    {
        var list = await _db.SalarySlips
            .Include(s => s.Employee)
            .Where(s => s.Year == year && s.Month == month)
            .OrderBy(s => s.Employee!.FullName)
            .ToListAsync();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9));
                page.Header()
                    .Text("Monthly Salary Report - " + new DateTime(year, month, 1).ToString("MMMM yyyy"))
                    .SemiBold().FontSize(14).FontColor(Colors.Blue.Medium);
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(def =>
                    {
                        def.ConstantColumn(120);
                        def.ConstantColumn(50);
                        def.ConstantColumn(50);
                        def.ConstantColumn(60);
                        def.ConstantColumn(50);
                        def.ConstantColumn(70);
                    });
                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Employee").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Present").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Absent").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Leave Ded.").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Overtime").SemiBold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Final Salary").SemiBold();
                    });
                    foreach (var s in list)
                    {
                        table.Cell().Padding(4).Text(s.Employee?.FullName ?? "-");
                        table.Cell().Padding(4).Text(s.PresentDays.ToString());
                        table.Cell().Padding(4).Text(s.AbsentDays.ToString());
                        table.Cell().Padding(4).Text(s.LeaveDeduction.ToString("N2"));
                        table.Cell().Padding(4).Text(s.OvertimeHours.ToString("N1"));
                        table.Cell().Padding(4).Text(s.FinalSalary.ToString("N2"));
                    }
                });
            });
        });
        return document.GeneratePdf();
    }
}
