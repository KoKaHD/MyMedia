using Frontend.Hybrid;
using Microsoft.Extensions.Logging;
namespace MyMEDIA.Frontend.Hybrid;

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
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // HttpClient apontado para a API
        builder.Services.AddSingleton(sp =>
            new HttpClient { BaseAddress = new Uri("https://localhost:7001") });

        // Services
        // Make sure AuthService is defined and the correct using is present
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<ApiService>();

        return builder.Build();
    }
}