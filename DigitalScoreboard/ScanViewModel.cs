using System.Collections.ObjectModel;
using DigitalScoreboard.Infrastructure;

namespace DigitalScoreboard;


public partial class ScanViewModel(
    INavigator navigator,
    IDialogs dialogs,
    ILogger<ScanViewModel> logger,
    IScoreboardManager scoreboardManager
) : ObservableObject, IPageLifecycleAware
{
    [ObservableProperty] string actionDescription = "";
    [ObservableProperty] IScoreboard? selectedScoreboard;

    public ObservableCollection<IScoreboard> Scoreboards => scoreboardManager.Scoreboards;

    partial void OnSelectedScoreboardChanged(IScoreboard? value)
    {
        if (value != null)
            _ = this.ConnectToScoreboard(value);
    }

    async Task ConnectToScoreboard(IScoreboard sb)
    {
        try
        {
            scoreboardManager.StopScan();
            this.ActionDescription = "Connecting to " + sb.HostName;
            await scoreboardManager.Connect(sb);
            await navigator.NavigateTo("Scoreboard");
        }
        catch (Exception ex)
        {
            await dialogs.Alert("Error", "Failed to connect to " + sb.HostName);
            logger.LogWarning(ex, "Failed to connect to scoreboard");
            this.Scan();
        }
    }

    [RelayCommand]
    async void Scan()
    {
        var access = await scoreboardManager.StartScan(null!);
        if (access == AccessState.Available)
        {
            this.ActionDescription = "Scanning for Scoreboards";
        }
        else
        {
            logger.LogWarning("User denied BLE permissions");
            await dialogs.Alert("Permission", "Unable to scan for scoreboards due to permission: " + access);
        }
    }

    public void OnAppearing()
    {
        this.Scan();
    }

    public void OnDisappearing()
    {
        scoreboardManager.StopScan();
    }
}
