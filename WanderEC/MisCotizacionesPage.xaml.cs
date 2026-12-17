using WanderEC.Datos;
using WanderEC.Modelos;

namespace WanderEC;

public partial class MisCotizacionesPage : ContentPage
{
    private readonly string _nombreUsuario;

    public MisCotizacionesPage(string nombreUsuario)
    {
        InitializeComponent();
        _nombreUsuario = nombreUsuario;

        // La fecha de inicio no puede ser hoy ni anterior
        DpFechaInicio.MinimumDate = DateTime.Today.AddDays(1);
        DpFechaInicio.Date = DateTime.Today.AddDays(7);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var db = await BaseDatos.ObtenerConexionAsync();

            // Solo las cotizaciones de este turista
            CvCotizaciones.ItemsSource = await db.Table<CotizacionesModel>()
                .Where(c => c.NombreUsuario == _nombreUsuario)
                .OrderByDescending(c => c.Id)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"No se pudieron cargar tus cotizaciones: {ex.Message}", "Aceptar");
        }
    }

    private async void OnReservarClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: CotizacionesModel cotizacion } boton)
            return;

        DateTime fechaInicio = DpFechaInicio.Date ?? DateTime.Today.AddDays(7);

        bool confirmar = await DisplayAlertAsync(
            "Confirmar reserva",
            $"{cotizacion.Destino} · Paquete {cotizacion.TipoPaquete}\n" +
            $"Inicio: {fechaInicio:dd/MM/yyyy}\n" +
            $"Total: ${cotizacion.Total:N2}",
            "Reservar",
            "Cancelar");

        if (!confirmar) return;

        try
        {
            boton.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            // Buscamos los datos del cliente para guardarlos junto con la reserva
            var cliente = await db.Table<UsuariosModel>()
                .Where(u => u.NombreUsuario == _nombreUsuario)
                .FirstOrDefaultAsync();

            await db.InsertAsync(new ReservasModel
            {
                Destino = cotizacion.Destino,
                Dias = cotizacion.Dias,
                NumeroPersonas = cotizacion.Viajeros,
                TipoPaquete = cotizacion.TipoPaquete,
                TotalEstimado = cotizacion.Total,
                FechaInicio = fechaInicio,
                FechaCreacion = DateTime.Now,
                Estado = "Pendiente",
                NombreUsuario = _nombreUsuario,
                NombreCliente = cliente?.Nombre ?? cotizacion.NombreCliente,
                Correo = cliente?.Correo ?? cotizacion.Correo,
                Telefono = cliente?.Telefono ?? cotizacion.Telefono
            });

            boton.Text = "✔ Reservado";
        }
        catch (Exception ex)
        {
            boton.IsEnabled = true;
            await DisplayAlertAsync("Error", $"No se pudo crear la reserva: {ex.Message}", "Aceptar");
        }
    }
}