using Microsoft.Extensions.Logging;
using SafeRoute.Interfaces;
using SafeRoute.Services;
using SafeRoute.ViewModels;
using SafeRoute.Views;

namespace SafeRoute;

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


        // Pages
        builder.Services.AddSingleton<DashboardPage>();


        // Shell
        builder.Services.AddSingleton<AppShell>();


        // ViewModels
        builder.Services.AddSingleton<DashboardViewModel>();


        // Services
        builder.Services.AddSingleton<ILocationService, LocationService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<IWeatherService, WeatherService>();
        builder.Services.AddSingleton<ISafetyService, SafetyService>();

        // New worldwide search service
        builder.Services.AddSingleton<IGeocodingService, GeocodingService>();


#if DEBUG
        builder.Logging.AddDebug();
#endif


        return builder.Build();
    }
}