namespace WanderEC;

public partial class MainPage : ContentPage
{
    private readonly string _nombreUsuario;

    public MainPage(string nombreUsuario)
    {
        InitializeComponent();
        _nombreUsuario = nombreUsuario;
        LblSaludo.Text = $"¡Bienvenido/a, {_nombreUsuario}!";
    }

    private async void OnAbrirUsuariosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new UsuariosPage());
    }

    private async void OnAbrirDestinosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new DestinosPage());
    }

    private async void OnAbrirReservasClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReservasPage());
    }

    private async void OnAbrirCotizacionesClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CotizacionesPage());
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Cerrar sesión",
            "¿Deseas salir de tu sesión actual?",
            "Sí, salir",
            "Cancelar");

        if (!confirmar) return;

        // Volvemos a la pantalla de selección de perfil y reemplazamos la raíz para no regresar con "Atrás"
        if (Window != null)
        {
            Window.Page = new NavigationPage(new BienvenidaPage())
            {
                BarBackgroundColor = Color.FromArgb("#DCE9E2"),
                BarTextColor = Color.FromArgb("#514B59")
            };
        }
    }
}