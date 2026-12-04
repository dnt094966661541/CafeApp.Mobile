using CafeApp.Mobile.ViewModels;

namespace CafeApp.Mobile.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage(SignUpViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}