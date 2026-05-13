namespace DigitalScoreboard;


public partial class App : Application
{
    public App()
    {
        this.InitializeComponent();
        FillLabel.Wireup();
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new(new AppShell());
}
