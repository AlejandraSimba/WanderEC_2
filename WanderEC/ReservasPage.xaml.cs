using WanderEC.Datos;

using WanderEC.Modelos;

namespace WanderEC;

public partial class ReservasPage : ContentPage

{

    private ReservasModel? _reservaEnEdicion;

    private List<ReservasModel> _todasLasReservas = new();

    private List<DestinosModel> _destinosDisponibles = new();

    private bool _actualizandoFechasInternamente = false;

    public ReservasPage()

    {

        InitializeComponent();

        DpFechaInicio.Date = DateTime.Today.AddDays(1);

        DpFechaRegreso.Date = DateTime.Today.AddDays(2);

    }

    protected override async void OnAppearing()

    {

        base.OnAppearing();

        await CargarDatosInicialesAsync();

    }

    /// <summary>

    /// Carga los destinos para el selector y las reservas existentes desde SQLite.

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

            _todasLasReservas = await db.Table<ReservasModel>()

                .OrderByDescending(r => r.Id)

                .ToListAsync();

            AplicarFiltroBusqueda();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error", $"No se pudieron cargar las reservas: {ex.Message}", "Aceptar");

        }

    }

    private void AplicarFiltroBusqueda()

    {

        string texto = SbBuscar.Text?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(texto))

        {

            CvReservas.ItemsSource = _todasLasReservas;

            return;

        }

        var filtradas = _todasLasReservas

            .Where(r =>

                (!string.IsNullOrWhiteSpace(r.Destino) && r.Destino.ToLowerInvariant().Contains(texto)) ||

                (!string.IsNullOrWhiteSpace(r.TipoPaquete) && r.TipoPaquete.ToLowerInvariant().Contains(texto)))

            .ToList();

        CvReservas.ItemsSource = filtradas;

    }

    public void OnBuscarTextChanged(object? sender, TextChangedEventArgs e)

    {

        AplicarFiltroBusqueda();

    }

    /// <summary>

    /// Sincroniza la fecha de regreso cuando cambian la fecha de inicio o los días.

    /// </summary>

    private void OnFechaInicioSelected(object? sender, DateChangedEventArgs e)

    {

        if (_actualizandoFechasInternamente) return;

        if (int.TryParse(TxtDias.Text, out int dias) && dias >= 1 && dias <= 30)

        {

            _actualizandoFechasInternamente = true;

            DpFechaRegreso.Date = (e.NewDate ?? DateTime.Today).AddDays(dias);

            _actualizandoFechasInternamente = false;

        }

    }

    /// <summary>

    /// Calcula los días automáticamente si el usuario ajusta la fecha de regreso.

    /// </summary>

    private void OnFechaRegresoSelected(object? sender, DateChangedEventArgs e)

    {

        if (_actualizandoFechasInternamente) return;

        DateTime fechaRegreso = (e.NewDate ?? DateTime.Today).Date;

        DateTime fechaInicio = (DpFechaInicio.Date ?? DateTime.Today).Date;

        int diferenciaDias = (fechaRegreso - fechaInicio).Days;

        if (diferenciaDias >= 1 && diferenciaDias <= 30)

        {

            _actualizandoFechasInternamente = true;

            TxtDias.Text = diferenciaDias.ToString();

            _actualizandoFechasInternamente = false;

            ActualizarVistaPreviaTotal();

        }

    }

    private void OnParametroCalculoChanged(object? sender, EventArgs e)

    {

        if (!_actualizandoFechasInternamente && int.TryParse(TxtDias.Text, out int dias) && dias >= 1 && dias <= 30)

        {

            _actualizandoFechasInternamente = true;

            DpFechaRegreso.Date = (DpFechaInicio.Date ?? DateTime.Today).AddDays(dias);

            _actualizandoFechasInternamente = false;

        }

        ActualizarVistaPreviaTotal();

    }

    /// <summary>

    /// Calcula el costo total según precio base del destino, días, personas y multiplicador del paquete.

    /// </summary>

    private decimal CalcularTotalEstimado()

    {

        string? nombreDestino = PkrDestino.SelectedItem as string;

        string? paquete = PkrTipoPaquete.SelectedItem as string;

        if (string.IsNullOrWhiteSpace(nombreDestino) ||

            string.IsNullOrWhiteSpace(paquete) ||

            !int.TryParse(TxtDias.Text, out int dias) || dias < 1 ||

            !int.TryParse(TxtNumeroPersonas.Text, out int personas) || personas < 1)

        {

            return 0m;

        }

        var destinoObj = _destinosDisponibles.FirstOrDefault(d => d.Nombre == nombreDestino);

        decimal precioBase = destinoObj?.PrecioBase ?? 60.00m;

        // Económico (-10%), Equilibrado (tarifa estándar), Sostenible (+15% por compensación ecológica)

        decimal factorPaquete = paquete switch

        {

            "Económico" => 0.90m,

            "Sostenible" => 1.15m,

            _ => 1.00m

        };

        return Math.Round(precioBase * dias * personas * factorPaquete, 2);

    }

    private void ActualizarVistaPreviaTotal()

    {

        decimal total = CalcularTotalEstimado();

        LblTotalEstimado.Text = $"Total estimado: ${total:F2}";

    }

    private async void OnGuardarClicked(object? sender, EventArgs e)

    {

        string? destino = PkrDestino.SelectedItem as string;

        string? tipoPaquete = PkrTipoPaquete.SelectedItem as string;

        // 1. Validar selección de destino y paquete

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

        // 2. Validar días (1 a 30) y número de personas (1 a 10)

        if (!int.TryParse(TxtDias.Text?.Trim(), out int dias) || dias < 1 || dias > 30)

        {

            await DisplayAlertAsync("Validación", "Los días deben ser un número entero entre 1 y 30.", "Aceptar");

            return;

        }

        if (!int.TryParse(TxtNumeroPersonas.Text?.Trim(), out int personas) || personas < 1 || personas > 10)

        {

            await DisplayAlertAsync("Validación", "El número de personas debe estar entre 1 y 10.", "Aceptar");

            return;

        }

        // 3. Validar que la fecha de regreso sea posterior a la de salida

        DateTime fechaSalida = (DpFechaInicio.Date ?? DateTime.Today).Date;

        DateTime fechaRegreso = (DpFechaRegreso.Date ?? DateTime.Today).Date;

        if (fechaRegreso <= fechaSalida)

        {

            await DisplayAlertAsync("Validación", "La fecha de regreso debe ser posterior a la fecha de salida.", "Aceptar");

            return;

        }

        decimal totalEstimado = CalcularTotalEstimado();

        try

        {

            BtnGuardar.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            if (_reservaEnEdicion == null)

            {

                var nuevaReserva = new ReservasModel

                {

                    Destino = destino,

                    Dias = dias,

                    NumeroPersonas = personas,

                    TipoPaquete = tipoPaquete,

                    TotalEstimado = totalEstimado,

                    FechaInicio = fechaSalida,

                    FechaCreacion = DateTime.Now

                };

                await db.InsertAsync(nuevaReserva);

                await DisplayAlertAsync("Éxito", "Reserva creada correctamente.", "Aceptar");

            }

            else

            {

                _reservaEnEdicion.Destino = destino;

                _reservaEnEdicion.Dias = dias;

                _reservaEnEdicion.NumeroPersonas = personas;

                _reservaEnEdicion.TipoPaquete = tipoPaquete;

                _reservaEnEdicion.TotalEstimado = totalEstimado;

                _reservaEnEdicion.FechaInicio = fechaSalida;

                await db.UpdateAsync(_reservaEnEdicion);

                await DisplayAlertAsync("Éxito", "Reserva actualizada correctamente.", "Aceptar");

            }

            LimpiarFormulario();

            await CargarDatosInicialesAsync();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo guardar la reserva: {ex.Message}", "Aceptar");

        }

        finally

        {

            BtnGuardar.IsEnabled = true;

        }

    }

    private void OnEditarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: ReservasModel reserva })

            return;

        _reservaEnEdicion = reserva;

        _actualizandoFechasInternamente = true;

        PkrDestino.SelectedItem = reserva.Destino;

        PkrTipoPaquete.SelectedItem = reserva.TipoPaquete;

        TxtDias.Text = reserva.Dias.ToString();

        TxtNumeroPersonas.Text = reserva.NumeroPersonas.ToString();

        DpFechaInicio.Date = reserva.FechaInicio;

        DpFechaRegreso.Date = reserva.FechaInicio.AddDays(reserva.Dias);

        _actualizandoFechasInternamente = false;

        ActualizarVistaPreviaTotal();

        LblTituloFormulario.Text = $"Editando reserva #{reserva.Id}";

        BtnGuardar.Text = "Actualizar";

    }

    private async void OnEliminarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: ReservasModel reserva })

            return;

        bool confirmar = await DisplayAlertAsync(

            "Confirmar eliminación",

            $"¿Deseas cancelar y eliminar la reserva a '{reserva.Destino}'?",

            "Eliminar",

            "Cancelar");

        if (!confirmar) return;

        try

        {

            var db = await BaseDatos.ObtenerConexionAsync();

            await db.DeleteAsync(reserva);

            if (_reservaEnEdicion?.Id == reserva.Id)

            {

                LimpiarFormulario();

            }

            await CargarDatosInicialesAsync();

            await DisplayAlertAsync("Eliminado", "La reserva fue eliminada.", "Aceptar");

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo eliminar la reserva: {ex.Message}", "Aceptar");

        }

    }

    private void OnLimpiarClicked(object? sender, EventArgs e)

    {

        LimpiarFormulario();

    }

    private void LimpiarFormulario()

    {

        _reservaEnEdicion = null;

        _actualizandoFechasInternamente = true;

        PkrDestino.SelectedItem = null;

        PkrTipoPaquete.SelectedItem = null;

        TxtDias.Text = string.Empty;

        TxtNumeroPersonas.Text = string.Empty;

        DpFechaInicio.Date = DateTime.Today.AddDays(1);

        DpFechaRegreso.Date = DateTime.Today.AddDays(2);

        _actualizandoFechasInternamente = false;

        LblTotalEstimado.Text = "Total estimado: $0.00";

        LblTituloFormulario.Text = "Nueva reserva";

        BtnGuardar.Text = "Guardar";

    }

}
