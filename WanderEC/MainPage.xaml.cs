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

        // Reemplazamos la raíz de la ventana para volver limpiamente al Login

        if (Window != null)

        {

            var loginNav = new NavigationPage(new LoginPage())

            {

                BarBackgroundColor = Color.FromArgb("#1E72BA"),

                BarTextColor = Colors.White

            };

            Window.Page = loginNav;

        }

    }

}
