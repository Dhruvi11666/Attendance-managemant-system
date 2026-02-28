namespace AttendanceSystem.Services;

/// <summary>Stores the last password reset link in development (no email sent).</summary>
public static class DevResetLinkStore
{
    private static string? _lastResetLink;
    private static readonly object Lock = new();

    public static void Set(string? link)
    {
        lock (Lock) { _lastResetLink = link; }
    }

    public static string? GetAndClear()
    {
        lock (Lock)
        {
            var link = _lastResetLink;
            _lastResetLink = null;
            return link;
        }
    }
}
