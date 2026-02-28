using Microsoft.AspNetCore.Identity.UI.Services;

namespace AttendanceSystem.Services;

/// <summary>No-op email sender for production when no SMTP is configured (password reset emails will not be sent).</summary>
public class NoOpEmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage) => Task.CompletedTask;
}
