using Microsoft.AspNetCore.Identity.UI.Services;
using System.Text.RegularExpressions;

namespace AttendanceSystem.Services;

/// <summary>In development: captures the password reset link instead of sending email. No email is actually sent.</summary>
public class DevelopmentEmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // Extract first href from the HTML (Identity puts the reset link in an anchor tag)
        var match = Regex.Match(htmlMessage, @"href=""(https?://[^""]+)""", RegexOptions.IgnoreCase);
        if (!match.Success)
            match = Regex.Match(htmlMessage, @"href=""(/[^""]*)""", RegexOptions.IgnoreCase);
        if (match.Success)
            DevResetLinkStore.Set(match.Groups[1].Value);
        else
            DevResetLinkStore.Set(null);
        return Task.CompletedTask;
    }
}
