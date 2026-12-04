using CafeApp.Mobile.Services;
using CafeApp.Mobile.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.RegularExpressions;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace CafeApp.Mobile.ViewModels;

public partial class SignInViewModel : ObservableObject
{
    private readonly IAuthService _auth;

    public SignInViewModel(IAuthService auth) => _auth = auth;

    [ObservableProperty] private string phone = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string errorMessage = string.Empty;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isPasswordHidden = true;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    [RelayCommand]
    private void TogglePassword() => IsPasswordHidden = !IsPasswordHidden;

    [RelayCommand]
    private async Task SignInAsync()
    {
        ErrorMessage = string.Empty;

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

        IsBusy = true;
        var result = await _auth.SignInAsync(Phone!, Password);
        IsBusy = false;

        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        // TODO tuần sau: chuyển sang màn hình Menu (khách) hoặc Quản lý (chủ quán)
        await Shell.Current.DisplayAlert("Cà Phê App", result.Message, "OK");
    }

    [RelayCommand]
    private Task GoToSignUpAsync() => Shell.Current.GoToAsync(nameof(SignUpPage));
}