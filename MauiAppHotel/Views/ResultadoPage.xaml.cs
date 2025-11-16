namespace MauiAppHotel;

[QueryProperty(nameof(DadosReserva), "DadosReserva")]
public partial class ResultadoPage : ContentPage
{
    public object DadosReserva
    {
        set
        {
            BindingContext = value;
        }
    }

    public ResultadoPage()
    {
        InitializeComponent();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("main");
    }
}
