namespace Blog.Infrastructure.Identity;

public class PasswordResetOptions
{
    public const string SectionName = "PasswordReset";

    public string BaseUrl { get; set; } = "https://localhost";
}
