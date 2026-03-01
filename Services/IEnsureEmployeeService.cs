using AttendanceSystem.Models;

namespace AttendanceSystem.Services;

/// <summary>Ensures the current user has an Employee record (auto-creates one if missing) so employee pages work for self-registered users.</summary>
public interface IEnsureEmployeeService
{
    /// <summary>Returns the current user's employee record, creating one from their account if it doesn't exist. Returns null if not logged in.</summary>
    Task<Employee?> EnsureEmployeeForCurrentUserAsync();
}
