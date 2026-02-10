using Blog.Application.Common.Interfaces;
using Blog.Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Blog.Web.Endpoints;

public class Users : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapIdentityApi<ApplicationUser>();

        groupBuilder.MapPost("signin", Login)
            .AllowAnonymous()
            .WithName("SignIn");

        groupBuilder.MapPost("forgot-password", ForgotPassword)
            .AllowAnonymous()
            .WithName("ForgotPassword");

        groupBuilder.MapPost("reset-password", ResetPassword)
            .AllowAnonymous()
            .WithName("ResetPassword");
    }

    public static async Task<IResult> Login(LoginRequest request, SignInManager<ApplicationUser> signInManager)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["Email"] = new[] { "Email and password are required." }
            });

        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;
        var result = await signInManager.PasswordSignInAsync(request.Email, request.Password, isPersistent: false, lockoutOnFailure: true);

        if (!result.Succeeded)
            return TypedResults.Problem("Invalid email or password.", statusCode: StatusCodes.Status401Unauthorized);

        return TypedResults.Empty;
    }

    public static async Task<IResult> ForgotPassword(ForgotPasswordRequest request, IIdentityService identityService, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return TypedResults.BadRequest();

        var result = await identityService.ForgotPasswordAsync(request.Email.Trim());
        return result.Succeeded ? TypedResults.Ok() : TypedResults.ValidationProblem(new Dictionary<string, string[]> { [""] = result.Errors.ToArray() });
    }

    public static async Task<IResult> ResetPassword(ResetPasswordRequest request, IIdentityService identityService, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Token) || string.IsNullOrWhiteSpace(request.NewPassword))
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [""] = new[] { "Email, token, and new password are required." }
            });

        var result = await identityService.ResetPasswordAsync(request.Email.Trim(), request.Token, request.NewPassword);
        if (result.Succeeded)
            return TypedResults.Ok();

        return TypedResults.ValidationProblem(new Dictionary<string, string[]>
        {
            [""] = result.Errors.Length > 0 ? result.Errors : new[] { "Invalid or expired reset link. Please request a new password reset." }
        });
    }
}

public record LoginRequest(string Email, string Password);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Token, string NewPassword);
