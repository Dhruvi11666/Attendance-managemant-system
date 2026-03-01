using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using QRCoder;
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

/// <summary>QR and Face attendance - no email/login required for check-in.</summary>
public class ScanController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IAttendanceService _attendanceService;

    public ScanController(ApplicationDbContext db, IAttendanceService attendanceService)
    {
        _db = db;
        _attendanceService = attendanceService;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Qr()
    {
        return View("QrScan");
    }

    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [HttpPost]
    public async Task<IActionResult> QrCheckIn([FromBody] QrCheckInRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.QrCode))
            return Json(new { success = false, message = "QR code is required." });

        var employee = await _db.Employees
            .FirstOrDefaultAsync(e => e.IsActive && e.QrCode == request.QrCode.Trim());
        if (employee == null)
            return Json(new { success = false, message = "Invalid or unknown QR code." });

        var hasCheckIn = await _attendanceService.HasCheckedInTodayAsync(employee.Id);
        var hasCheckOut = await _attendanceService.HasCheckedOutTodayAsync(employee.Id);

        if (!hasCheckIn)
        {
            var ok = await _attendanceService.CheckInAsync(employee.Id, "QR");
            return Json(new { success = ok, message = ok ? $"Check-in recorded for {employee.FullName}." : "Already checked in today.", action = "checkin" });
        }
        if (!hasCheckOut)
        {
            var ok = await _attendanceService.CheckOutAsync(employee.Id, "QR");
            return Json(new { success = ok, message = ok ? $"Check-out recorded for {employee.FullName}." : "Already checked out.", action = "checkout" });
        }
        return Json(new { success = false, message = "You have already completed today's attendance.", action = "done" });
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Face()
    {
        return View("FaceCheckIn");
    }

    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [HttpPost]
    public async Task<IActionResult> FaceCheckIn([FromBody] FaceCheckInRequest request)
    {
        if (request?.Descriptor == null || request.Descriptor.Length < 128)
            return Json(new { success = false, message = "Invalid face data." });

        var employees = await _db.Employees
            .Where(e => e.IsActive && e.FaceDescriptorJson != null)
            .Select(e => new { e.Id, e.FullName, e.FaceDescriptorJson })
            .ToListAsync();

        if (employees.Count == 0)
            return Json(new { success = false, message = "No faces registered yet." });

        int? bestId = null;
        double bestDistance = double.MaxValue;
        const double threshold = 0.6;

        foreach (var emp in employees)
        {
            if (string.IsNullOrEmpty(emp.FaceDescriptorJson)) continue;
            try
            {
                var stored = JsonSerializer.Deserialize<float[]>(emp.FaceDescriptorJson);
                if (stored == null || stored.Length < 128) continue;
                var dist = EuclideanDistance(request.Descriptor, stored);
                if (dist < bestDistance && dist < threshold)
                {
                    bestDistance = dist;
                    bestId = emp.Id;
                }
            }
            catch { /* skip */ }
        }

        if (bestId == null)
            return Json(new { success = false, message = "No matching face found. Register your face first." });

        var hasCheckIn = await _attendanceService.HasCheckedInTodayAsync(bestId.Value);
        var hasCheckOut = await _attendanceService.HasCheckedOutTodayAsync(bestId.Value);
        var empName = employees.First(e => e.Id == bestId).FullName;

        if (!hasCheckIn)
        {
            var ok = await _attendanceService.CheckInAsync(bestId.Value, "Face");
            return Json(new { success = ok, message = ok ? $"Check-in recorded for {empName}." : "Already checked in.", action = "checkin" });
        }
        if (!hasCheckOut)
        {
            var ok = await _attendanceService.CheckOutAsync(bestId.Value, "Face");
            return Json(new { success = ok, message = ok ? $"Check-out recorded for {empName}." : "Already checked out.", action = "checkout" });
        }
        return Json(new { success = false, message = "Attendance already completed for today.", action = "done" });
    }

    /// <summary>Gets or auto-creates an Employee for the current user so QR and Face features work without admin setup.</summary>
    private async Task<Employee?> EnsureEmployeeAndGetAsync(ICurrentUserService currentUser)
    {
        await currentUser.EnsureLoadedAsync();
        if (currentUser.EmployeeId != null)
        {
            var existing = await _db.Employees.FindAsync(currentUser.EmployeeId);
            if (existing != null) return existing;
        }
        if (string.IsNullOrEmpty(currentUser.UserId) || currentUser.User == null) return null;
        var user = currentUser.User;
        var newEmp = new Employee
        {
            UserId = user.Id,
            FullName = string.IsNullOrWhiteSpace(user.FullName) ? (user.Email ?? user.UserName ?? "Employee") : user.FullName,
            Department = "",
            Designation = "Employee",
            JoinDate = DateTime.Today,
            QrCode = Guid.NewGuid().ToString("N"),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        _db.Employees.Add(newEmp);
        if (!string.Equals(user.RoleName, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            user.RoleName = "Employee";
            _db.Users.Update(user);
        }
        await _db.SaveChangesAsync();
        return newEmp;
    }

    [Authorize]
    public async Task<IActionResult> MyQr([FromServices] ICurrentUserService currentUser)
    {
        var emp = await EnsureEmployeeAndGetAsync(currentUser);
        if (emp == null) return Forbid();
        ViewBag.QrCode = emp.QrCode;
        ViewBag.FullName = emp.FullName;
        return View();
    }

    /// <summary>In-built QR code image for the current user's attendance code. No external API.</summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> QrImage([FromServices] ICurrentUserService currentUser, [FromQuery] int size = 200)
    {
        var emp = await EnsureEmployeeAndGetAsync(currentUser);
        if (emp == null || string.IsNullOrEmpty(emp.QrCode)) return NotFound();
        var pixelsPerModule = Math.Max(4, Math.Min(20, size / 10));
        using var qrGenerator = new QRCodeGenerator();
        var qrData = qrGenerator.CreateQrCode(emp.QrCode, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrData);
        var png = qrCode.GetGraphic(pixelsPerModule);
        return File(png, "image/png");
    }

    [Authorize]
    public async Task<IActionResult> RegisterFace([FromServices] ICurrentUserService currentUser)
    {
        var emp = await EnsureEmployeeAndGetAsync(currentUser);
        if (emp == null) return Forbid();
        return View();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> SaveFace([FromBody] SaveFaceRequest request, [FromServices] ICurrentUserService currentUser)
    {
        if (request?.Descriptor == null || request.Descriptor.Length < 128)
            return Json(new { success = false, message = "Invalid request." });
        var emp = await EnsureEmployeeAndGetAsync(currentUser);
        if (emp == null) return Json(new { success = false, message = "Employee not found." });

        emp.FaceDescriptorJson = JsonSerializer.Serialize(request.Descriptor);
        emp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Face registered successfully." });
    }

    private static double EuclideanDistance(float[] a, float[] b)
    {
        if (a == null || b == null || a.Length != b.Length) return double.MaxValue;
        double sum = 0;
        for (int i = 0; i < Math.Min(a.Length, b.Length); i++)
        {
            var d = a[i] - b[i];
            sum += d * d;
        }
        return Math.Sqrt(sum);
    }
}

public class QrCheckInRequest { public string? QrCode { get; set; } }
public class FaceCheckInRequest { public float[]? Descriptor { get; set; } }
public class SaveFaceRequest { public float[]? Descriptor { get; set; } }
