using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly ICurrentUserService _currentUser;
    private readonly IReportPdfService _reportPdf;

    public ReportsController(ICurrentUserService currentUser, IReportPdfService reportPdf)
    {
        _currentUser = currentUser;
        _reportPdf = reportPdf;
    }

    public async Task<IActionResult> Index(int? year, int? month)
    {
        await _currentUser.EnsureLoadedAsync();
        if (!_currentUser.IsAdmin) return Forbid();
        ViewBag.Year = year ?? DateTime.Today.Year;
        ViewBag.Month = month ?? DateTime.Today.Month;
        return View();
    }

    public async Task<IActionResult> MonthlyAttendancePdf(int year, int month)
    {
        await _currentUser.EnsureLoadedAsync();
        if (!_currentUser.IsAdmin) return Forbid();
        var pdf = await _reportPdf.GenerateMonthlyAttendancePdfAsync(year, month);
        return File(pdf, "application/pdf", $"Attendance_{year}_{month:D2}.pdf");
    }

    public async Task<IActionResult> MonthlySalaryPdf(int year, int month)
    {
        await _currentUser.EnsureLoadedAsync();
        if (!_currentUser.IsAdmin) return Forbid();
        var pdf = await _reportPdf.GenerateMonthlySalaryPdfAsync(year, month);
        return File(pdf, "application/pdf", $"SalaryReport_{year}_{month:D2}.pdf");
    }
}
