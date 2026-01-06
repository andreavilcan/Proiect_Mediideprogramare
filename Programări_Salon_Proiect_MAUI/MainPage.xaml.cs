using System;
using Microsoft.Maui.Controls;

namespace Programări_Salon_Proiect_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        var email = EmailEntry.Text;
        var password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Completează email și parola.";
            ErrorLabel.IsVisible = true;
            return;
        }

        try
        {
            App.CurrentUserEmail = EmailEntry.Text.Trim();
            await Navigation.PushAsync(new ClientHomePage());
            if (email.Contains("admin"))
            {
                Application.Current.MainPage =
                    new NavigationPage(new AdminHomePage());
            }
            else
            {
                Application.Current.MainPage =
                    new NavigationPage(new ClientHomePage());
            }
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
        }
    }
}