namespace DigitalScoreboard;


public enum TimerType
{
    Clock,
    Countdown
}


public partial class FullTimerViewModel : ObservableObject,
    IQueryAttributable,
    IDisposable
{
    TimeSpan timeRemaining;
    TimeSpan timeRemainingOrig;
    TimerType timerType;
    IDisposable? timerSub;


    [ObservableProperty] string timeRemainingText = "";


    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        this.timerType = (TimerType)query["Type"];
        var time = (int)query["Time"];

        this.timeRemainingOrig = this.timerType == TimerType.Countdown
            ? TimeSpan.FromSeconds(time)
            : TimeSpan.FromMinutes(time);

        this.timeRemaining = this.timeRemainingOrig;
        this.SetTimeRemaining();
    }


    [RelayCommand]
    void Toggle()
    {
        if (this.timerSub != null)
        {
            this.KillTimer();
            if (this.timerType == TimerType.Countdown)
            {
                this.timeRemaining = this.timeRemainingOrig;
                this.SetTimeRemaining();
            }
        }
        else
        {
            this.timerSub = Observable
                .Interval(TimeSpan.FromSeconds(1))
                .Subscribe(_ =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        this.timeRemaining = this.timeRemaining.Subtract(TimeSpan.FromSeconds(1));
                        this.SetTimeRemaining();
                    });
                });
        }
    }


    void SetTimeRemaining()
    {
        if (this.timerType == TimerType.Clock)
        {
            this.TimeRemainingText = this.timeRemaining.ToGameClock();
        }
        else
        {
            this.TimeRemainingText = Convert
                .ToInt32(Math.Floor(this.timeRemaining.TotalSeconds))
                .ToString();
        }
    }


    void KillTimer()
    {
        this.timerSub?.Dispose();
        this.timerSub = null;
    }

    public void Dispose() => this.KillTimer();
}
