using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Programări_Salon_Proiect_MAUI.Models;
using Programări_Salon_Proiect_MAUI.Services;

namespace Programări_Salon_Proiect_MAUI;

public partial class ProgramareNouaPage : ContentPage
{
    private readonly RestService _restService = new();
    private List<ServiceDto> _servicii = new();

    public ProgramareNouaPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await IncarcaServiciiAsync();
    }

    private async Task IncarcaServiciiAsync()
    {
        try
        {
            _servicii = await _restService.GetServiciiAsync();
            ServiciiPicker.ItemsSource = _servicii;
            ServiciiPicker.ItemDisplayBinding = new Binding(nameof(ServiceDto.Nume));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu pot încărca serviciile.\n{ex.Message}", "OK");
        }
    }

    private async void OnSalveazaProgramareClicked(object sender, EventArgs e)
    {
        try
        {
            if (ServiciiPicker.SelectedItem is not ServiceDto serviciuSelectat)
            {
                await DisplayAlert("Atenție", "Selectează un serviciu.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(App.CurrentUserEmail))
            {
                await DisplayAlert("Eroare", "Nu ești logat(ă).", "OK");
                return;
            }

            var dataOra = DataPicker.Date.Date + OraPicker.Time;

            var dto = new CreateProgramareDto
            {
                ServiceId = serviciuSelectat.Id,
                ClientEmail = App.CurrentUserEmail,
                DataOra = dataOra
            };

            await _restService.CreateProgramareAsync(dto);

            await DisplayAlert("Succes", "Programarea a fost salvată.", "OK");
            await Navigation.PushAsync(new ProgramarileMelePage());
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu am putut salva programarea.\n{ex.Message}", "OK");
        }
    }
}