#if IOS || MACCATALYST
using Foundation;
using UIKit;
#endif

namespace DigitalScoreboard;


public partial class ScoreboardPage : Shiny.Maui.Controls.FloatingPanel.ShinyContentPage
{
    public ScoreboardPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
#if IOS
        UIApplication.SharedApplication.SetStatusBarOrientation(UIInterfaceOrientation.LandscapeLeft, false);
        UIDevice.CurrentDevice.SetValueForKey(
            NSNumber.FromNInt((int)UIInterfaceOrientation.LandscapeLeft),
            new NSString("orientation")
        );
#elif ANDROID
        Platform.CurrentActivity!.RequestedOrientation = Android.Content.PM.ScreenOrientation.Landscape;
#endif
    }


    protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        base.OnNavigatedFrom(args);

#if IOS
        UIApplication.SharedApplication.SetStatusBarOrientation(UIInterfaceOrientation.Unknown, false);
        UIDevice.CurrentDevice.SetValueForKey(
            NSNumber.FromNInt((int)UIInterfaceOrientation.Unknown),
            new NSString("orientation")
        );
#elif ANDROID
        Platform.CurrentActivity!.RequestedOrientation = Android.Content.PM.ScreenOrientation.Unspecified;
#endif
    }
}
