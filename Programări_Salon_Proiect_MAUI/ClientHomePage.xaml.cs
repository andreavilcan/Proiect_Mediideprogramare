using System;
using Microsoft.Maui.Controls;

namespace Programări_Salon_Proiect_MAUI;

public partial class ClientHomePage : ContentPage
{
    public ClientHomePage()
    {
        InitializeComponent();
    }

    private async void OnProgrameazaClicked(object sender, EventArgs e)
    {
        // du-te la pagina de programare nouă
        await Navigation.PushAsync(new ProgramareNouaPage());
    }

    private async void OnProgramarileMeleClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProgramarileMelePage());
    }
}