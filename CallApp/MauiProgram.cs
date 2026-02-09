using CallApp.Services;
using CallApp.ViewModels;
using CallApp.Views;

namespace CallApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<IFirebaseAuthService, FirebaseAuthService>();
        builder.Services.AddSingleton<IContactsService, ContactsService>();
        builder.Services.AddSingleton<IPeerConnectionService, PeerConnectionService>();
        builder.Services.AddSingleton<IMediaShareService, MediaShareService>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
