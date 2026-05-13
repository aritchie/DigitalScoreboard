using DigitalScoreboard.Infrastructure;

namespace DigitalScoreboard;


public partial class ScoreboardViewModel : ObservableObject,
    IPageLifecycleAware,
    IQueryAttributable,
    IDisposable
{
    readonly IDeviceDisplay display;
    readonly IScoreboardManager scoreboardManager;
    readonly IDialogs dialogs;
    IDisposable? eventSub;
    IDisposable? connSub;
    IDisposable? clockSub;


    public ScoreboardViewModel(
        IDialogs dialogs,
        IScoreboardManager scoreboardManager,
        IDeviceDisplay display
    )
    {
        this.dialogs = dialogs;
        this.display = display;
        this.scoreboardManager = scoreboardManager;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query) {}

    public IScoreboard Game => this.scoreboardManager.Current!;

    [ObservableProperty] string connectionInfo = "";
    [ObservableProperty] int period;
    [ObservableProperty] int playClock;
    [ObservableProperty] TimeSpan periodClock;
    [ObservableProperty] int down;
    [ObservableProperty] int yardsToGo;

    [ObservableProperty] string homeTeamName = "";
    [ObservableProperty] int homeTeamScore;
    [ObservableProperty] bool homeTeamPossession;
    [ObservableProperty] int homeTeamTimeouts;

    [ObservableProperty] string awayTeamName = "";
    [ObservableProperty] int awayTeamScore;
    [ObservableProperty] int awayTeamTimeouts;

    [RelayCommand]
    Task TogglePlayClock() => this.Game.TogglePlayClock();

    [RelayCommand]
    Task TogglePeriodClock() => this.Game.TogglePeriodClock();

    [RelayCommand]
    Task TogglePossession() => this.Game.TogglePossession();

    [RelayCommand]
    async Task SetYardsToGo()
    {
        var result = await this.dialogs.Prompt(
            "YTD",
            "Enter yards-to-go",
            keyboard: Keyboard.Numeric
        );
        if (Int32.TryParse(result, out var ytg) && ytg > 0 && ytg < 100)
            await this.Game.SetYardsToGo(ytg);
    }

    [RelayCommand]
    Task IncrementDown() => this.Game.IncrementDown();

    [RelayCommand]
    Task DecrementTimeout(string cmd) => this.Game.UseTimeout(cmd == "home");

    [RelayCommand]
    async Task IncrementPeriod()
    {
        var result = await this.dialogs.Confirm("Increment Quarter?", "Next");
        if (result)
            await this.Game.IncrementPeriod();
    }

    [RelayCommand]
    async Task AddScore(string cmd)
    {
        var s = cmd.Split(':');
        var homeTeam = s[0] == "home";
        var value = Int32.Parse(s[1]);
        var current = homeTeam ? this.Game.Home.Score : this.Game.Away.Score;
        var newScore = current + value;
        await this.Game.SetScore(homeTeam, newScore);
    }

    [RelayCommand]
    async Task SetScore(string cmd)
    {
        var homeTeam = cmd == "home";
        var value = await this.dialogs.Prompt(
            "Score",
            $"{cmd.ToUpper()} Team Score?",
            keyboard: Keyboard.Numeric
        );
        if (Int32.TryParse(value, out var score))
            await this.Game.SetScore(homeTeam, score);
    }

    [RelayCommand]
    async Task StartAllClocks()
    {
        await this.Game.TogglePlayClock();
        await this.Game.TogglePeriodClock();
    }

    public void OnAppearing()
    {
        this.SetFromGame();

        this.eventSub = this.Game
            .WhenEvent()
            .Subscribe(e =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    this.SetFromGame();
                    if (e == ScoreboardEvent.Sync)
                        this.PeriodClock = this.Game.PeriodClock;
                });
            });

        this.connSub = this.Game
            .WhenConnectedChanged()
            .Subscribe(connected =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    switch (this.Game.Type)
                    {
                        case ScoreboardType.Self:
                            break;

                        case ScoreboardType.BleHost:
                            this.ConnectionInfo = connected
                                ? "Client Connected"
                                : "Connect to " + this.Game.HostName;
                            break;

                        case ScoreboardType.BleClient:
                            this.ConnectionInfo = connected
                                ? "Connected to " + this.Game.HostName
                                : "Connecting to " + this.Game.HostName;
                            break;
                    }
                });
            });

        this.clockSub = this.Game
            .ObserveClocks()
            .Subscribe(x =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    this.PeriodClock = x.Period;
                    this.PlayClock = x.Play;
                });
            });

        this.display.KeepScreenOn = true;
    }


    public void OnDisappearing()
    {
        this.display.KeepScreenOn = false;
        this.Dispose();
    }


    public void Dispose()
    {
        this.eventSub?.Dispose();
        this.connSub?.Dispose();
        this.clockSub?.Dispose();
    }


    void SetFromGame()
    {
        this.HomeTeamName = this.Game.Home.Name;
        this.HomeTeamScore = this.Game.Home.Score;
        this.HomeTeamTimeouts = this.Game.Home.Timeouts;
        this.AwayTeamName = this.Game.Away.Name;
        this.AwayTeamScore = this.Game.Away.Score;
        this.AwayTeamTimeouts = this.Game.Away.Timeouts;
        this.Period = this.Game.Period;
        this.Down = this.Game.Down;
        this.YardsToGo = this.Game.YardsToGo;
        this.HomeTeamPossession = this.Game.HomePossession;
    }
}
