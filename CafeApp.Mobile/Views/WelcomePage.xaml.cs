namespace CafeApp.Mobile.Views;

public partial class WelcomePage : ContentPage
{
    public WelcomePage() => InitializeComponent();

    private async void OnSignInClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(SignInPage));

    private async void OnSignUpClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(SignUpPage));
}