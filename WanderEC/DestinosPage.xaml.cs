using System.Globalization;

using WanderEC.Datos;

using WanderEC.Modelos;

namespace WanderEC;

public partial class DestinosPage : ContentPage

{

    // Si es null, creamos un nuevo destino; si tiene valor, actualizamos ese registro

    private DestinosModel? _destinoEnEdicion;

    // Lista en memoria para filtrar sin ir a SQLite en cada tecla presionada

    private List<DestinosModel> _todosLosDestinos = new();

    public DestinosPage()

    {

        InitializeComponent();

    }

    protected override async void OnAppearing()

    {

        base.OnAppearing();

        await CargarDestinosAsync();

    }

    /// <summary>

    /// Carga todos los destinos almacenados en SQLite.

    /// </summary>

    private async Task CargarDestinosAsync()

    {

        try

        {

            var db = await BaseDatos.ObtenerConexionAsync();

            _todosLosDestinos = await db.Table<DestinosModel>()

                .OrderByDescending(d => d.Id)

                .ToListAsync();

            AplicarFiltroBusqueda();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error", $"No se pudieron cargar los destinos: {ex.Message}", "Aceptar");

        }

    }

    /// <summary>

    /// Filtra destinos por nombre, región o descripción.

    /// </summary>

    private void AplicarFiltroBusqueda()

    {

        string texto = SbBuscar.Text?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(texto))

        {

            CvDestinos.ItemsSource = _todosLosDestinos;

            return;

        }

        var filtrados = _todosLosDestinos

            .Where(d =>

                (!string.IsNullOrWhiteSpace(d.Nombre) && d.Nombre.ToLowerInvariant().Contains(texto)) ||

                (!string.IsNullOrWhiteSpace(d.Region) && d.Region.ToLowerInvariant().Contains(texto)) ||

                (!string.IsNullOrWhiteSpace(d.Descripcion) && d.Descripcion.ToLowerInvariant().Contains(texto)))

            .ToList();

        CvDestinos.ItemsSource = filtrados;

    }

    public void OnBuscarTextChanged(object? sender, TextChangedEventArgs e)

    {

        AplicarFiltroBusqueda();

    }

    public async void OnGuardarClicked(object? sender, EventArgs e)

    {

        string nombre = TxtNombre.Text?.Trim() ?? string.Empty;

        string? region = PkrRegion.SelectedItem as string;

        string descripcion = EdtDescripcion.Text?.Trim() ?? string.Empty;

        string precioTexto = TxtPrecioBase.Text?.Trim().Replace(',', '.') ?? string.Empty;

        bool ecoturismo = SwEcoturismo.IsToggled;

        // 1. Validar campos obligatorios

        if (string.IsNullOrWhiteSpace(nombre))

        {

            await DisplayAlertAsync("Validación", "El nombre del destino es obligatorio.", "Aceptar");

            return;

        }

        if (string.IsNullOrWhiteSpace(region))

        {

            await DisplayAlertAsync("Validación", "Debe seleccionar una región de Ecuador.", "Aceptar");

            return;

        }

        if (string.IsNullOrWhiteSpace(descripcion))

        {

            await DisplayAlertAsync("Validación", "La descripción del destino es obligatoria.", "Aceptar");

            return;

        }

        // 2. Validar formato numérico y valor positivo del precio base

        if (!decimal.TryParse(precioTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precioBase) || precioBase <= 0)

        {

            await DisplayAlertAsync("Validación", "Ingrese un precio base numérico mayor que cero (ej. 75.00).", "Aceptar");

            return;

        }

        try

        {

            BtnGuardar.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            if (_destinoEnEdicion == null)

            {

                var nuevoDestino = new DestinosModel

                {

                    Nombre = nombre,

                    Region = region,

                    Descripcion = descripcion,

                    PrecioBase = Math.Round(precioBase, 2),

                    Ecoturismo = ecoturismo

                };

                await db.InsertAsync(nuevoDestino);

                await DisplayAlertAsync("Éxito", "Destino guardado correctamente.", "Aceptar");

            }

            else

            {

                _destinoEnEdicion.Nombre = nombre;

                _destinoEnEdicion.Region = region;

                _destinoEnEdicion.Descripcion = descripcion;

                _destinoEnEdicion.PrecioBase = Math.Round(precioBase, 2);

                _destinoEnEdicion.Ecoturismo = ecoturismo;

                await db.UpdateAsync(_destinoEnEdicion);

                await DisplayAlertAsync("Éxito", "Destino actualizado correctamente.", "Aceptar");

            }

            LimpiarFormulario();

            await CargarDestinosAsync();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo guardar el destino: {ex.Message}", "Aceptar");

        }

        finally

        {

            BtnGuardar.IsEnabled = true;

        }

    }

    private void OnEditarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: DestinosModel destino })

            return;

        _destinoEnEdicion = destino;

        TxtNombre.Text = destino.Nombre;

        PkrRegion.SelectedItem = destino.Region;

        EdtDescripcion.Text = destino.Descripcion;

        TxtPrecioBase.Text = destino.PrecioBase.ToString("0.00", CultureInfo.InvariantCulture);

        SwEcoturismo.IsToggled = destino.Ecoturismo;

        LblTituloFormulario.Text = $"Editando destino #{destino.Id}";

        BtnGuardar.Text = "Actualizar";

    }

    private async void OnEliminarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: DestinosModel destino })

            return;

        bool confirmar = await DisplayAlertAsync(

            "Confirmar eliminación",

            $"¿Deseas eliminar el destino '{destino.Nombre}'?",

            "Eliminar",

            "Cancelar");

        if (!confirmar) return;

        try

        {

            var db = await BaseDatos.ObtenerConexionAsync();

            await db.DeleteAsync(destino);

            if (_destinoEnEdicion?.Id == destino.Id)

            {

                LimpiarFormulario();

            }

            await CargarDestinosAsync();

            await DisplayAlertAsync("Eliminado", "El destino fue eliminado.", "Aceptar");

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo eliminar el destino: {ex.Message}", "Aceptar");

        }

    }

    private void OnLimpiarClicked(object? sender, EventArgs e)

    {

        LimpiarFormulario();

    }

    private void LimpiarFormulario()

    {

        _destinoEnEdicion = null;

        TxtNombre.Text = string.Empty;

        PkrRegion.SelectedItem = null;

        EdtDescripcion.Text = string.Empty;

        TxtPrecioBase.Text = string.Empty;

        SwEcoturismo.IsToggled = true;

        LblTituloFormulario.Text = "Nuevo destino";

        BtnGuardar.Text = "Guardar";

    }

}
