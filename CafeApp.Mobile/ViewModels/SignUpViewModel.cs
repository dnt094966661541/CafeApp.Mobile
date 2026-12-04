using CafeApp.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.RegularExpressions;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace CafeApp.Mobile.ViewModels;

public partial class SignUpViewModel : ObservableObject
{
    private readonly IAuthService _auth;

    public SignUpViewModel(IAuthService auth) => _auth = auth;

    [ObservableProperty] private string fullName = string.Empty;
    [ObservableProperty] private string phone = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string confirmPassword = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string errorMessage = string.Empty;
    [ObservableProperty] private bool isBusy;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    [RelayCommand]
    private async Task SignUpAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(FullName))
        {
            ErrorMessage = "Vui lòng nhập họ tên";
            return;
        }
        if (!Regex.IsMatch(Phone ?? "", @"^(0|\+84)\d{9}$"))
        {
            ErrorMessage = "Số điện thoại không hợp lệ (ví dụ: 0901234567)";
            return;
        }
        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
        {
            ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự";
            return;
        }
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Mật khẩu nhập lại không khớp";
            return;
        }

        IsBusy = true;
        var result = await _auth.SignUpAsync(FullName.Trim(), Phone!, Password);
        IsBusy = false;

        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        await Shell.Current.DisplayAlert("Cà Phê App", "Đăng ký thành công! Hãy đăng nhập.", "OK");
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private Task BackAsync() => Shell.Current.GoToAsync("..");
}