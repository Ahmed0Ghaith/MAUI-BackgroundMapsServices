using Foundation;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace BackgroundMapsServices
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
