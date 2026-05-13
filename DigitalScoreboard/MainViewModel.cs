using DigitalScoreboard.Infrastructure;
using DigitalScoreboard.Infrastructure.Impl;

namespace DigitalScoreboard;


public partial class MainViewModel(
    INavigator navigator,
    IDialogs dialogs,
    AppSettings appSettings,
    IScoreboardManager scoreboardManager
) : ObservableObject, IPageLifecycleAware
{
    [RelayCommand]
    async Task GoToCurrent()
    {
        if (scoreboardManager.Current != null)
            await navigator.NavigateTo("Scoreboard");
    }

    [RelayCommand]
    async Task NewGame()
    {
        if (scoreboardManager.Current != null)
            await this.ConfirmEndGame();

#if MACCATALYST
        await scoreboardManager.Create(true);
        await navigator.NavigateTo("Scoreboard");
#else
        var type = await dialogs.ActionSheet(
            "Game Type",
            "Cancel",
            null,
            "Hosted",
            "Connect",
            "Self"
        );
        switch (type)
        {
            case "Connect":
                await navigator.NavigateTo("Scan");
                break;

            case "Hosted":
                await scoreboardManager.Create(true);
                await navigator.NavigateTo("Scoreboard");
                break;

            case "Self":
                await scoreboardManager.Create(false);
                await navigator.NavigateTo("Scoreboard");
                break;
        }
#endif
    }

    [RelayCommand]
    Task EndGame() => this.ConfirmEndGame();

    [RelayCommand]
    Task GoToSettings() => navigator.NavigateTo("Settings");

    [RelayCommand]
    Task HalfTime() => navigator.NavigateTo("FullTimer", args:
    [
        ("Type", (object)TimerType.Clock),
        ("Time", (object)appSettings.BreakTimeMins)
    ]);

    [RelayCommand]
    Task GoToPlayClock() => navigator.NavigateTo("FullTimer", args:
    [
        ("Type", (object)TimerType.Countdown),
        ("Time", (object)appSettings.PlayClock)
    ]);

    [ObservableProperty] bool hasCurrentGame;

    public void OnAppearing()
    {
        this.HasCurrentGame = scoreboardManager.Current != null;
    }

    public void OnDisappearing() {}

    async Task ConfirmEndGame()
    {
        var c = scoreboardManager.Current!;
        var details = $"QTR: {c.Period} ({c.PeriodClock:c}) - {c.Home.Name}: {c.Home.Score} / {c.Away.Name}: {c.Away.Score}";
        var result = await dialogs.Confirm(
            "Resume Game?",
            "Are you sure you want to end current game? " + details
        );
        if (!result)
            return;

        await scoreboardManager.EndCurrent();
        this.HasCurrentGame = false;
    }
}
