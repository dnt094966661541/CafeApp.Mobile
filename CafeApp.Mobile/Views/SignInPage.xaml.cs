using CafeApp.Mobile.ViewModels;

namespace CafeApp.Mobile.Views;

public partial class SignInPage : ContentPage
{
    public SignInPage(SignInViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}