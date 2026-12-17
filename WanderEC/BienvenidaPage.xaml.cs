namespace WanderEC;

public partial class BienvenidaPage : ContentPage
{
    public BienvenidaPage()
    {
        InitializeComponent();
    }

    private async void OnAdministradorClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage("Administrador"));
    }

    private async void OnTuristaClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage("Turista"));
    }
}