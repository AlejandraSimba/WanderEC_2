using WanderEC.Datos;

using WanderEC.Modelos;

namespace WanderEC;

public partial class CotizacionesPage : ContentPage

{

    private CotizacionesModel? _cotizacionEnEdicion;

    private List<CotizacionesModel> _todasLasCotizaciones = new();

    private List<DestinosModel> _destinosDisponibles = new();

    public CotizacionesPage()

    {

        InitializeComponent();

    }

    protected override async void OnAppearing()

    {

        base.OnAppearing();

        await CargarDatosInicialesAsync();

    }

    /// <summary>

    /// Carga los destinos disponibles y las cotizaciones guardadas en SQLite.

    /// </summary>

    private async Task CargarDatosInicialesAsync()

    {

        try

        {

            var db = await BaseDatos.ObtenerConexionAsync();

            _destinosDisponibles = await db.Table<DestinosModel>()

                .OrderBy(d => d.Nombre)

                .ToListAsync();

            PkrDestino.ItemsSource = _destinosDisponibles.Select(d => d.Nombre).ToList();

            _todasLasCotizaciones = await db.Table<CotizacionesModel>()

                .OrderByDescending(c => c.Id)

                .ToListAsync();

            AplicarFiltroBusqueda();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error", $"No se pudieron cargar las cotizaciones: {ex.Message}", "Aceptar");

        }

    }

    private void AplicarFiltroBusqueda()

    {

        string texto = SbBuscar.Text?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(texto))

        {

            CvCotizaciones.ItemsSource = _todasLasCotizaciones;

            return;

        }

        var filtradas = _todasLasCotizaciones

            .Where(c =>

                (!string.IsNullOrWhiteSpace(c.Destino) && c.Destino.ToLowerInvariant().Contains(texto)) ||

                (!string.IsNullOrWhiteSpace(c.TipoPaquete) && c.TipoPaquete.ToLowerInvariant().Contains(texto)))

            .ToList();

        CvCotizaciones.ItemsSource = filtradas;

    }

public void OnBuscarTextChanged(object? sender, TextChangedEventArgs e)

    {

        AplicarFiltroBusqueda();

    }

    private void OnParametroCotizacionChanged(object? sender, EventArgs e)

    {

        ActualizarTotalEnPantalla();

    }

    private void OnEcoturismoToggled(object? sender, ToggledEventArgs e)

    {

        ActualizarTotalEnPantalla();

    }

    /// <summary>

    /// Calcula el total de la cotización según destino, días, viajeros, paquete y modo ecoturismo.

    /// </summary>

    private decimal CalcularTotal()

    {

        string? nombreDestino = PkrDestino.SelectedItem as string;

        string? paquete = PkrTipoPaquete.SelectedItem as string;

        if (string.IsNullOrWhiteSpace(nombreDestino) ||

            string.IsNullOrWhiteSpace(paquete) ||

            !int.TryParse(TxtDias.Text, out int dias) || dias < 1 ||

            !int.TryParse(TxtViajeros.Text, out int viajeros) || viajeros < 1)

        {

            return 0m;

        }

        var destinoObj = _destinosDisponibles.FirstOrDefault(d => d.Nombre == nombreDestino);

        decimal precioBase = destinoObj?.PrecioBase ?? 60.00m;

        decimal factorPaquete = paquete switch

        {

            "Económico" => 0.90m,

            "Sostenible" => 1.15m,

            _ => 1.00m

        };

        decimal subtotal = precioBase * dias * viajeros * factorPaquete;

        // Si se activa el modo ecoturismo, sumamos un 8% para compensar la huella de carbono

        if (SwEcoturismo.IsToggled)

        {

            subtotal *= 1.08m;

        }

        return Math.Round(subtotal, 2);

    }

    private void ActualizarTotalEnPantalla()

    {

        decimal total = CalcularTotal();

        LblTotalCotizacion.Text = $"Total cotizado: ${total:F2}";

    }

    private async void OnGuardarClicked(object? sender, EventArgs e)

    {

        string? destino = PkrDestino.SelectedItem as string;

        string? tipoPaquete = PkrTipoPaquete.SelectedItem as string;

        bool ecoturismo = SwEcoturismo.IsToggled;

        if (string.IsNullOrWhiteSpace(destino))

        {

            await DisplayAlertAsync("Validación", "Debe seleccionar un destino.", "Aceptar");

            return;

        }

        if (string.IsNullOrWhiteSpace(tipoPaquete))

        {

            await DisplayAlertAsync("Validación", "Debe seleccionar un tipo de paquete.", "Aceptar");

            return;

        }

        if (!int.TryParse(TxtDias.Text?.Trim(), out int dias) || dias < 1 || dias > 30)

        {

            await DisplayAlertAsync("Validación", "Los días deben ser un número entero entre 1 y 30.", "Aceptar");

            return;

        }

        if (!int.TryParse(TxtViajeros.Text?.Trim(), out int viajeros) || viajeros < 1 || viajeros > 10)

        {

            await DisplayAlertAsync("Validación", "El número de viajeros debe estar entre 1 y 10.", "Aceptar");

            return;

        }

        decimal total = CalcularTotal();

        try

        {

            BtnGuardar.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            if (_cotizacionEnEdicion == null)

            {

                var nuevaCotizacion = new CotizacionesModel

                {

                    Destino = destino,

                    Dias = dias,

                    Viajeros = viajeros,

                    TipoPaquete = tipoPaquete,

                    Ecoturismo = ecoturismo,

                    Total = total

                };

                await db.InsertAsync(nuevaCotizacion);

                await DisplayAlertAsync("Éxito", "Cotización guardada correctamente.", "Aceptar");

            }

            else

            {

                _cotizacionEnEdicion.Destino = destino;

                _cotizacionEnEdicion.Dias = dias;

                _cotizacionEnEdicion.Viajeros = viajeros;

                _cotizacionEnEdicion.TipoPaquete = tipoPaquete;

                _cotizacionEnEdicion.Ecoturismo = ecoturismo;

                _cotizacionEnEdicion.Total = total;

                await db.UpdateAsync(_cotizacionEnEdicion);

                await DisplayAlertAsync("Éxito", "Cotización actualizada correctamente.", "Aceptar");

            }

            LimpiarFormulario();

            await CargarDatosInicialesAsync();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo guardar la cotización: {ex.Message}", "Aceptar");

        }

        finally

        {

            BtnGuardar.IsEnabled = true;

        }

    }

    private void OnEditarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: CotizacionesModel cotizacion })

            return;

        _cotizacionEnEdicion = cotizacion;

        PkrDestino.SelectedItem = cotizacion.Destino;

        PkrTipoPaquete.SelectedItem = cotizacion.TipoPaquete;

        TxtDias.Text = cotizacion.Dias.ToString();

        TxtViajeros.Text = cotizacion.Viajeros.ToString();

        SwEcoturismo.IsToggled = cotizacion.Ecoturismo;

        ActualizarTotalEnPantalla();

        LblTituloFormulario.Text = $"Editando cotización #{cotizacion.Id}";

        BtnGuardar.Text = "Actualizar";

    }

    private async void OnEliminarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: CotizacionesModel cotizacion })

            return;

        bool confirmar = await DisplayAlertAsync(

            "Confirmar eliminación",

            $"¿Deseas eliminar la cotización de '{cotizacion.Destino}'?",

            "Eliminar",

            "Cancelar");

        if (!confirmar) return;

        try

        {

            var db = await BaseDatos.ObtenerConexionAsync();

            await db.DeleteAsync(cotizacion);

            if (_cotizacionEnEdicion?.Id == cotizacion.Id)

            {

                LimpiarFormulario();

            }

            await CargarDatosInicialesAsync();

            await DisplayAlertAsync("Eliminado", "La cotización fue eliminada.", "Aceptar");

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo eliminar la cotización: {ex.Message}", "Aceptar");

        }

    }

    private void OnLimpiarClicked(object? sender, EventArgs e)

    {

        LimpiarFormulario();

    }

    private void LimpiarFormulario()

    {

        _cotizacionEnEdicion = null;

        PkrDestino.SelectedItem = null;

        PkrTipoPaquete.SelectedItem = null;

        TxtDias.Text = string.Empty;

        TxtViajeros.Text = string.Empty;

        SwEcoturismo.IsToggled = false;

        LblTotalCotizacion.Text = "Total cotizado: $0.00";

        LblTituloFormulario.Text = "Nueva cotización";

        BtnGuardar.Text = "Guardar";

    }

}
