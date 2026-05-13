namespace DigitalScoreboard.Infrastructure;

public partial class RuleSet : ObservableObject
{
    [ObservableProperty] int breakTimeMins = 10;
    [ObservableProperty] int defaultYardsToGo = 10;
    [ObservableProperty] int downs = 4;
    [ObservableProperty] int maxTimeouts = 3;
    [ObservableProperty] int periods = 4;
    [ObservableProperty] int periodDurationMins = 15;
    [ObservableProperty] int playClock = 40;


    public byte[] ToBytes()
    {
        var bytes = new List<byte>();
        bytes.Add(Constants.BleIntents.SyncRules);

        bytes.Add(Convert.ToByte(this.BreakTimeMins));
        bytes.Add(Convert.ToByte(this.DefaultYardsToGo));
        bytes.Add(Convert.ToByte(this.Downs));
        bytes.Add(Convert.ToByte(this.MaxTimeouts));
        bytes.Add(Convert.ToByte(this.Periods));
        bytes.Add(Convert.ToByte(this.PeriodDurationMins));
        bytes.Add(Convert.ToByte(this.PlayClock));

        return bytes.ToArray();
    }


    public static RuleSet SetFromBytes(byte[] data)
    {
        var rs = new RuleSet();

        rs.BreakTimeMins = (int)data[1];
        rs.DefaultYardsToGo = (int)data[2];
        rs.Downs = (int)data[3];
        rs.MaxTimeouts = (int)data[4];
        rs.Periods = (int)data[5];
        rs.PeriodDurationMins = (int)data[6];
        rs.PlayClock = (int)data[7];

        return rs;
    }
}
