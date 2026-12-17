using WanderEC.Datos;
using WanderEC.Modelos;

namespace WanderEC;

public partial class TuristaPage : ContentPage
{
    private readonly string _nombreUsuario;

    // Lista en memoria con todos los destinos para filtrar por región sin volver a consultar
    private List<DestinosModel> _todosLosDestinos = new();

    public TuristaPage(string nombreUsuario)
    {
        InitializeComponent();
        _nombreUsuario = nombreUsuario;
        LblBienvenida.Text = $"¡Hola, {nombreUsuario}!";

        PkRegion.ItemsSource = new List<string> { "Todas", "Costa", "Sierra", "Oriente", "Galápagos" };
        PkRegion.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var db = await BaseDatos.ObtenerConexionAsync();
            _todosLosDestinos = await db.Table<DestinosModel>().ToListAsync();
            AplicarFiltro();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"No se pudieron cargar los destinos: {ex.Message}", "Aceptar");
        }
    }

    private async void OnCotizarClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CotizadorPage(_nombreUsuario));
    }

    private async void OnMisCotizacionesClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MisCotizacionesPage(_nombreUsuario));
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Cerrar sesión",
            "¿Deseas cerrar sesión?",
            "Cerrar sesión",
            "Cancelar");

        if (!confirmar) return;

        // Volvemos a la pantalla inicial y reemplazamos la raíz para no poder regresar con "Atrás"
        if (Window != null)
        {
            Window.Page = new NavigationPage(new BienvenidaPage())
            {
                BarBackgroundColor = Color.FromArgb("#DCE9E2"),
                BarTextColor = Color.FromArgb("#514B59")
            };
        }
    }

    private void OnRegionChanged(object? sender, EventArgs e)
    {
        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        string region = PkRegion.SelectedItem as string ?? "Todas";

        CvDestinos.ItemsSource = region == "Todas"
            ? _todosLosDestinos
            : _todosLosDestinos.Where(d => d.Region == region).ToList();
    }
}