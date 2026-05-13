using CommunityToolkit.Maui;
using DigitalScoreboard.Infrastructure;
using DigitalScoreboard.Infrastructure.Impl;

namespace DigitalScoreboard;


public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp
            .CreateBuilder()
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseShinyShell(x => x
                .Add<MainPage, MainViewModel>(registerRoute: false)
                .Add<ScoreboardPage, ScoreboardViewModel>("Scoreboard")
                .Add<ScanPage, ScanViewModel>("Scan")
                .Add<SettingsPage, SettingsViewModel>("Settings")
                .Add<FullTimerPage, FullTimerViewModel>("FullTimer")
            )
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("electron.ttf", "electron");
            });

#if DEBUG
        builder.Logging.SetMinimumLevel(LogLevel.Trace);
        builder.Logging.AddDebug();
#endif
        RegisterServices(builder.Services);

        return builder.Build();
    }


    static void RegisterServices(IServiceCollection s)
    {
        s.AddSingleton(DeviceDisplay.Current);
        s.AddSingleton<AppSettings>();
        s.AddBluetoothScoreboardServices();
    }
}
