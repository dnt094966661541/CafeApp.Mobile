namespace CafeApp.Mobile.Services;

public record AuthResult(bool Success, string Message);

public interface IAuthService
{
    Task<AuthResult> SignInAsync(string phone, string password);
    Task<AuthResult> SignUpAsync(string fullName, string phone, string password);
}