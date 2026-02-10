using Blog.Application.Common.Models;

namespace Blog.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<string?> GetUserNameAsync(string userId);

    Task<bool> IsInRoleAsync(string userId, string role);

    Task<bool> AuthorizeAsync(string userId, string policyName);

    Task<(Result Result, string UserId)> CreateUserAsync(string userName, string password);

    Task<Result> DeleteUserAsync(string userId);

    Task<Result> ForgotPasswordAsync(string email);

    Task<Result> ResetPasswordAsync(string email, string token, string newPassword);
}
