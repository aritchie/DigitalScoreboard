namespace DigitalScoreboard.Infrastructure;


public partial class AppSettings : RuleSet
{
    public void SetRuleSet(string name)
    {
        if (!this.SavedRules.ContainsKey(name))
            throw new InvalidOperationException("No ruleset named " + name);

        var rules = this.SavedRules[name];
        rules.BreakTimeMins = this.BreakTimeMins;

        this.OnPropertyChanged(nameof(this.SavedRules));
    }


    public void SaveCurrentRuleSet(string name)
    {
        this.SavedRules.Remove(name);
        this.SavedRules.Add(name, new RuleSet
        {
            PlayClock = this.PlayClock,
            PeriodDurationMins = this.PeriodDurationMins,
            BreakTimeMins = this.BreakTimeMins,
            Periods = this.Periods,
            Downs = this.Downs,
            DefaultYardsToGo = this.DefaultYardsToGo,
            MaxTimeouts = this.MaxTimeouts
        });
        this.OnPropertyChanged(nameof(this.SavedRules));
    }


    public Dictionary<string, RuleSet> SavedRules { get; set; } = new();

    [ObservableProperty] string advertisingName = "1234";
    [ObservableProperty] string homeTeam = "Home";
    [ObservableProperty] string awayTeam = "Away";
}
