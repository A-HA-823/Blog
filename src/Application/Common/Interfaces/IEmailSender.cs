namespace Blog.Application.Common.Interfaces;

public interface IEmailSender
{
    Task SendPasswordResetEmailAsync(string email, string resetLink, CancellationToken cancellationToken = default);
}
