using Android.App;
using Android.Content.PM;
using Microsoft.Maui;

namespace Programări_Salon_Proiect_MAUI;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize |
                           ConfigChanges.Orientation |
                           ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout |
                           ConfigChanges.SmallestScreenSize)]
public class MainActivity : MauiAppCompatActivity
{
}