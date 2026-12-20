
using Microsoft.Extensions.Logging;
using CoffeeShopApp.Data;
using CoffeeShopApp.Services;

namespace CoffeeShopApp;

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

        // Register SQLite database
        builder.Services.AddSingleton<AppDatabase>();

        // Register authentication service
        builder.Services.AddSingleton<AuthService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
