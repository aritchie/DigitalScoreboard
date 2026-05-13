using DigitalScoreboard.Infrastructure;

namespace DigitalScoreboard;


public partial class SettingsViewModel : ObservableObject, INavigationConfirmation
{
    readonly AppSettings settings;
    readonly IDialogs dialogs;
    bool isDirty;


    public SettingsViewModel(IDialogs dialogs, AppSettings settings)
    {
        this.dialogs = dialogs;
        this.settings = settings;
        this.SetValues();
    }


    [ObservableProperty] string advertisingName = "";
    [ObservableProperty] string ruleSetName = "";
    [ObservableProperty] int defaultYardsToGo;
    [ObservableProperty] int breakTimeMins;
    [ObservableProperty] int playClock;
    [ObservableProperty] int periodDuration;
    [ObservableProperty] int periods;
    [ObservableProperty] int downs;
    [ObservableProperty] int maxTimeouts;
    [ObservableProperty] string homeTeam = "";
    [ObservableProperty] string awayTeam = "";

    protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.PropertyName != nameof(SavedRuleSets))
            this.isDirty = true;
    }

    bool IsValid()
    {
        if (this.AdvertisingName.Length < 4 || this.AdvertisingName.Length > 8) return false;
        if (this.PlayClock < 10 || this.PlayClock > 120) return false;
        if (string.IsNullOrWhiteSpace(this.HomeTeam)) return false;
        if (string.IsNullOrWhiteSpace(this.AwayTeam)) return false;
        if (this.AwayTeam.Equals(this.HomeTeam, StringComparison.InvariantCultureIgnoreCase)) return false;
        if (this.PeriodDuration < 2 || this.PeriodDuration > 120) return false;
        if (this.Periods < 1 || this.Periods > 9) return false;
        if (this.Downs < 1 || this.Downs > 20) return false;
        if (this.MaxTimeouts < 1 || this.MaxTimeouts > 9) return false;
        if (this.BreakTimeMins < 1 || this.BreakTimeMins > 99) return false;
        if (this.DefaultYardsToGo < 10 || this.DefaultYardsToGo > 100) return false;
        return true;
    }


    [RelayCommand]
    void SwitchTeams()
    {
        var ht = this.HomeTeam;
        this.HomeTeam = this.AwayTeam ?? "";
        this.AwayTeam = ht ?? "";
    }


    [RelayCommand]
    async Task Save()
    {
        if (!this.IsValid()) return;

        settings.AdvertisingName = this.AdvertisingName!;
        settings.PlayClock = this.PlayClock;
        settings.HomeTeam = this.HomeTeam!;
        settings.AwayTeam = this.AwayTeam!;
        settings.PeriodDurationMins = this.PeriodDuration;
        settings.Periods = this.Periods;
        settings.Downs = this.Downs;
        settings.MaxTimeouts = this.MaxTimeouts;
        settings.BreakTimeMins = this.BreakTimeMins;
        settings.DefaultYardsToGo = this.DefaultYardsToGo;

        await this.dialogs.Alert("Saved", "Settings Saved");
        this.isDirty = false;
    }


    [RelayCommand]
    async Task SaveRuleSet()
    {
        if (!this.IsValid()) return;

        if (string.IsNullOrWhiteSpace(this.RuleSetName))
        {
            await this.dialogs.Alert("Error", "You must enter a rule set name");
        }
        else
        {
            settings.SaveCurrentRuleSet(this.RuleSetName!);
            this.SetValues();
            await this.dialogs.Alert("Saved", $"Ruleset '{this.RuleSetName}' saved successfully");
        }
    }


    [RelayCommand]
    async Task RestoreDefaultRules()
    {
        var result = await this.dialogs.Confirm("Confirm", "Set default rules");
        if (result)
        {
            var def = new RuleSet();
            settings.PeriodDurationMins = def.PeriodDurationMins;
            settings.Periods = def.Periods;
            settings.Downs = def.Downs;
            settings.MaxTimeouts = def.MaxTimeouts;
            settings.BreakTimeMins = def.BreakTimeMins;
            settings.DefaultYardsToGo = def.DefaultYardsToGo;

            this.SetValues();
            await this.dialogs.Alert("Done", "Default rules restored");
        }
    }


    public IList<RuleSetViewModel> SavedRuleSets => this.settings
        .SavedRules
        .Select(x => new RuleSetViewModel(
            x.Key,
            new AsyncRelayCommand(async () =>
            {
                var result = await this.dialogs.Confirm(
                    "Confirm",
                    $"Do you wish to load '{x.Key}' as your current rules?"
                );
                if (result)
                {
                    this.settings.SetRuleSet(x.Key);
                    this.OnPropertyChanged(nameof(SavedRuleSets));
                    await this.dialogs.Alert("Done", $"{x.Key} is now the active ruleset");
                }
            })
        ))
        .ToList();


    public async Task<bool> CanNavigate()
    {
        if (this.isDirty)
            return await this.dialogs.Confirm(
                "Unsaved Changes",
                "Changes were made but not saved. Continue back to Main Screen?"
            );

        return true;
    }


    void SetValues()
    {
        this.HomeTeam = this.settings.HomeTeam;
        this.AwayTeam = this.settings.AwayTeam;
        this.AdvertisingName = this.settings.AdvertisingName;

        this.PlayClock = this.settings.PlayClock;
        this.PeriodDuration = this.settings.PeriodDurationMins;
        this.Periods = this.settings.Periods;
        this.Downs = this.settings.Downs;
        this.MaxTimeouts = this.settings.MaxTimeouts;
        this.BreakTimeMins = this.settings.BreakTimeMins;
        this.DefaultYardsToGo = this.settings.DefaultYardsToGo;
        this.isDirty = false;
    }
}

public record RuleSetViewModel(string Name, ICommand Load);
