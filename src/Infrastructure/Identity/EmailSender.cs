using Blog.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Blog.Infrastructure.Identity;

public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendPasswordResetEmailAsync(string email, string resetLink, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Password reset requested for {Email}. Reset link: {ResetLink}",
            email,
            resetLink);
        // TODO: Replace with real email (e.g. SendGrid, SMTP) in production.
        return Task.CompletedTask;
    }
}
