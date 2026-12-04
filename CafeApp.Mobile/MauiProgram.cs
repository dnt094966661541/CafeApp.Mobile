using CafeApp.Mobile.Services;
using CafeApp.Mobile.ViewModels;
using CafeApp.Mobile.Views;
using Microsoft.Extensions.Logging;

namespace CafeApp.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IAuthService, MockAuthService>();

        builder.Services.AddTransient<SignInViewModel>();
        builder.Services.AddTransient<SignUpViewModel>();

        builder.Services.AddTransient<WelcomePage>();
        builder.Services.AddTransient<SignInPage>();
        builder.Services.AddTransient<SignUpPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}