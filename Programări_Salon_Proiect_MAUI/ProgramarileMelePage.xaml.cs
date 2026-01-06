using Programări_Salon_Proiect_MAUI.Services;

namespace Programări_Salon_Proiect_MAUI;

public partial class ProgramarileMelePage : ContentPage
{
    private readonly RestService _restService = new();

    public ProgramarileMelePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await IncarcaAsync();
    }

    private async Task IncarcaAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(App.CurrentUserEmail))
            {
                await DisplayAlert("Eroare", "Nu ești logat(ă).", "OK");
                return;
            }

            var toate = await _restService.GetProgramariAsync();

            var aleMele = toate
                .Where(p => (p.ClientEmail ?? "").Equals(App.CurrentUserEmail, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(p => p.DataOra)
                .Select(p => new ProgramareListItem
                {
                    Id = p.Id,
                    ServiceName = p.ServiceName ?? "(serviciu)",
                    DateText = p.DataOra.ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();

            ProgramariList.ItemsSource = aleMele;
            EmptyLabel.IsVisible = aleMele.Count == 0;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu pot încărca programările.\n{ex.Message}", "OK");
        }
    }

    private async void OnStergeClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is ProgramareListItem item)
        {
            var ok = await DisplayAlert("Confirmare", "Ștergi această programare?", "Da", "Nu");
            if (!ok) return;

            try
            {
                await _restService.DeleteProgramareAsync(item.Id);
                await IncarcaAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", $"Nu pot șterge programarea.\n{ex.Message}", "OK");
            }
        }
    }

    public class ProgramareListItem
    {
        public int Id { get; set; }
        public string? ServiceName { get; set; }
        public string? DateText { get; set; }
    }
}