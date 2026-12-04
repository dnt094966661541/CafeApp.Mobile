namespace CafeApp.Mobile.Services;

/// <summary>
/// Đăng nhập GIẢ LẬP cho tuần 2 (chưa có API).
/// Tuần sau thay bằng AuthService gọi ASP.NET Core Web API (JWT).
/// </summary>
public class MockAuthService : IAuthService
{
    private static readonly Dictionary<string, string> _users = new()
    {
        ["0901234567"] = "123456"
    };

    public async Task<AuthResult> SignInAsync(string phone, string password)
    {
        await Task.Delay(600);

        if (_users.TryGetValue(phone, out var pass) && pass == password)
            return new AuthResult(true, "Đăng nhập thành công");

        return new AuthResult(false, "Số điện thoại hoặc mật khẩu không đúng");
    }

    public async Task<AuthResult> SignUpAsync(string fullName, string phone, string password)
    {
        await Task.Delay(600);

        if (_users.ContainsKey(phone))
            return new AuthResult(false, "Số điện thoại này đã được đăng ký");

        _users[phone] = password;
        return new AuthResult(true, "Đăng ký thành công");
    }
}