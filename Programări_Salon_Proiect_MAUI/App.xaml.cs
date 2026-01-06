using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Programări_Salon_Proiect_MAUI;

public partial class App : Application
{
    public static string CurrentUserEmail { get; set; }
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(
            new NavigationPage(new MainPage())
        );
    }
}