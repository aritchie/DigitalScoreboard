using DigitalScoreboard.Infrastructure;
using DigitalScoreboard.Infrastructure.Impl;
using Microsoft.Maui.DevFlow.Agent;

namespace DigitalScoreboard;


public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp
            .CreateBuilder()
            .UseMauiApp<App>()
            .UseShiny()
            .UseShinyControls(x => x.AddDefaultMauiControlFeedback())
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
        builder.AddMauiDevFlowAgent();
#endif
        builder.Services.AddSingleton(DeviceDisplay.Current);
        builder.Services.AddShinyService<AppSettings>();
        builder.Services.AddBluetoothScoreboardServices();

        return builder.Build();
    }
}
