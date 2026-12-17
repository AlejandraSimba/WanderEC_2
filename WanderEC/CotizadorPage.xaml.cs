using WanderEC.Datos;
using WanderEC.Modelos;

namespace WanderEC;

public partial class CotizadorPage : ContentPage
{
    private readonly string _nombreUsuario;
    private List<DestinosModel> _destinos = new();

    // Datos de la última cotización calculada, para guardar exactamente lo que el turista vio
    private string _ultimoDestino = string.Empty;
    private int _ultimosDias;
    private int _ultimosViajeros;
    private decimal _ultimoPrecioBase;

    public CotizadorPage(string nombreUsuario)
    {
        InitializeComponent();
        _nombreUsuario = nombreUsuario;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var db = await BaseDatos.ObtenerConexionAsync();
            _destinos = await db.Table<DestinosModel>()
                .OrderBy(d => d.Nombre)
                .ToListAsync();

            PkrDestino.ItemsSource = _destinos.Select(d => d.Nombre).ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"No se pudieron cargar los destinos: {ex.Message}", "Aceptar");
        }
    }

    private async void OnCalcularClicked(object? sender, EventArgs e)
    {
        string? nombreDestino = PkrDestino.SelectedItem as string;

        if (string.IsNullOrWhiteSpace(nombreDestino))
        {
            await DisplayAlertAsync("Validación", "Selecciona un destino.", "Aceptar");
            return;
        }

        if (!int.TryParse(TxtDias.Text?.Trim(), out int dias) || dias < 1 || dias > 30)
        {
            await DisplayAlertAsync("Validación", "Los días deben ser un número entero entre 1 y 30.", "Aceptar");
            return;
        }

        if (!int.TryParse(TxtViajeros.Text?.Trim(), out int viajeros) || viajeros < 1 || viajeros > 50)
        {
            await DisplayAlertAsync("Validación", "El número de viajeros debe estar entre 1 y 50.", "Aceptar");
            return;
        }

        // El presupuesto es opcional: si está vacío no se compara
        decimal presupuesto = 0m;
        if (!string.IsNullOrWhiteSpace(TxtPresupuesto.Text) &&
            (!decimal.TryParse(TxtPresupuesto.Text.Trim(), out presupuesto) || presupuesto <= 0))
        {
            await DisplayAlertAsync("Validación", "El presupuesto debe ser un número mayor a 0 o dejarse vacío.", "Aceptar");
            return;
        }

        var destino = _destinos.FirstOrDefault(d => d.Nombre == nombreDestino);
        decimal precioBase = destino?.PrecioBase ?? 60.00m;

        // Recordamos los datos calculados para poder guardarlos después
        _ultimoDestino = nombreDestino;
        _ultimosDias = dias;
        _ultimosViajeros = viajeros;
        _ultimoPrecioBase = precioBase;

        // Misma fórmula del módulo de cotizaciones del administrador
        decimal economico = Calcular(precioBase, dias, viajeros, 0.90m);
        decimal equilibrado = Calcular(precioBase, dias, viajeros, 1.00m);
        decimal sostenible = Calcular(precioBase, dias, viajeros, 1.15m);

        MostrarPaquete(LblTotalEconomico, LblEstadoEconomico, economico, presupuesto, viajeros);
        MostrarPaquete(LblTotalEquilibrado, LblEstadoEquilibrado, equilibrado, presupuesto, viajeros);
        MostrarPaquete(LblTotalSostenible, LblEstadoSostenible, sostenible, presupuesto, viajeros);

        // Con un cálculo nuevo, los botones vuelven a estar disponibles
        RestablecerBotonGuardar(BtnGuardarEconomico);
        RestablecerBotonGuardar(BtnGuardarEquilibrado);
        RestablecerBotonGuardar(BtnGuardarSostenible);

        PanelResultados.IsVisible = true;
    }

    private async void OnGuardarPaqueteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: string paquete } boton)
            return;

        decimal factor = paquete switch
        {
            "Económico" => 0.90m,
            "Sostenible" => 1.15m,
            _ => 1.00m
        };

        try
        {
            boton.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            // Buscamos los datos del cliente para guardarlos junto con la cotización
            var cliente = await db.Table<UsuariosModel>()
                .Where(u => u.NombreUsuario == _nombreUsuario)
                .FirstOrDefaultAsync();

            await db.InsertAsync(new CotizacionesModel
            {
                Destino = _ultimoDestino,
                Dias = _ultimosDias,
                Viajeros = _ultimosViajeros,
                TipoPaquete = paquete,
                // El total mostrado no incluye el recargo del 8%, por eso queda en false
                Ecoturismo = false,
                Total = Calcular(_ultimoPrecioBase, _ultimosDias, _ultimosViajeros, factor),
                NombreUsuario = _nombreUsuario,
                NombreCliente = cliente?.Nombre ?? string.Empty,
                Correo = cliente?.Correo ?? string.Empty,
                Telefono = cliente?.Telefono ?? string.Empty
            });

            boton.Text = "✔ Guardado";
        }
        catch (Exception ex)
        {
            boton.IsEnabled = true;
            await DisplayAlertAsync("Error", $"No se pudo guardar la cotización: {ex.Message}", "Aceptar");
        }
    }

    private static void RestablecerBotonGuardar(Button boton)
    {
        boton.IsEnabled = true;
        boton.Text = "Guardar este paquete";
    }

    private static decimal Calcular(decimal precioBase, int dias, int viajeros, decimal factor)
    {
        return Math.Round(precioBase * dias * viajeros * factor, 2);
    }

    private static void MostrarPaquete(Label lblTotal, Label lblEstado, decimal total, decimal presupuesto, int viajeros)
    {
        // Mostramos el total del grupo y cuánto sale por persona
        lblTotal.Text = $"${total:N2} en total · ${total / viajeros:N2} por persona";

        if (presupuesto <= 0)
        {
            lblEstado.IsVisible = false;
            return;
        }

        lblEstado.IsVisible = true;

        if (total <= presupuesto)
        {
            lblEstado.Text = "✔ Dentro de tu presupuesto";
            lblEstado.TextColor = Colors.SeaGreen;
        }
        else
        {
            lblEstado.Text = $"Supera tu presupuesto por ${total - presupuesto:N2}";
            lblEstado.TextColor = Colors.IndianRed;
        }
    }
}   