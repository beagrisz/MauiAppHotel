namespace MauiAppHotel;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnConfirmarClicked(object sender, EventArgs e)
    {
        var dados = new
        {
            Nome = entryNome.Text,
            Quarto = pickerQuarto.SelectedItem?.ToString(),
            Hospedes = stepperHospedes.Value,
            Data = datePickerReserva.Date.ToString("dd/MM/yyyy")
        };

        await Shell.Current.GoToAsync("resultado", true, new Dictionary<string, object>
        {
            { "DadosReserva", dados }
        });
    }

    private async void OnSobreClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("sobre");
    }
}