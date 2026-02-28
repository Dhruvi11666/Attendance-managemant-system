using AttendanceSystem.Models;

namespace AttendanceSystem.Services;

public interface ICurrentUserService
{
    string? UserId { get; }
    ApplicationUser? User { get; }
    bool IsAdmin { get; }
    int? EmployeeId { get; }
    Employee? Employee { get; }
    Task EnsureLoadedAsync();
}
