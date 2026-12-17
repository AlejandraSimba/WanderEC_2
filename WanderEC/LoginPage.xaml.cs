using WanderEC.Datos;
using WanderEC.Modelos;

namespace WanderEC;

public partial class LoginPage : ContentPage
{
    // Perfil elegido en la pantalla inicial: "Administrador", "Turista" o vacío (sin restricción)
    private readonly string _perfil;

    public LoginPage() : this(string.Empty)
    {
    }

    public LoginPage(string perfil)
    {
        InitializeComponent();
        _perfil = perfil;

        if (!string.IsNullOrEmpty(_perfil))
        {
            Title = $"Ingreso {_perfil}";
        }

        // Solo los turistas pueden crear su propia cuenta
        BtnCrearCuenta.IsVisible = _perfil == "Turista";
    }

    // Se ejecuta al inicializar la página para asegurar que la BD y los usuarios existan
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await BaseDatos.ObtenerConexionAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error de base de datos", $"No se pudo preparar la base de datos: {ex.Message}", "Aceptar");
        }
    }

    private async void OnCrearCuentaClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegistroPage());
    }

    private async void OnIniciarSesionClicked(object? sender, EventArgs e)
    {
        LblMensajeError.IsVisible = false;
        LblMensajeError.Text = string.Empty;

        string usuarioIngresado = TxtUsuario.Text?.Trim() ?? string.Empty;
        string contrasenaIngresada = TxtContrasena.Text ?? string.Empty;

        // Validamos campos vacíos antes de consultar la base de datos
        if (string.IsNullOrWhiteSpace(usuarioIngresado) || string.IsNullOrWhiteSpace(contrasenaIngresada))
        {
            MostrarError("Debe ingresar el usuario y la contraseña.");
            return;
        }

        try
        {
            // Bloqueamos el botón temporalmente para evitar envíos múltiples
            BtnIniciarSesion.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            // Buscamos el usuario en la tabla Usuario por su nombre de acceso
            var usuarioEncontrado = await db.Table<Usuario>()
                .Where(u => u.NombreUsuario == usuarioIngresado)
                .FirstOrDefaultAsync();

            // Verificamos existencia y comparamos contraseña con PBKDF2 + sal
            if (usuarioEncontrado == null ||
                !BaseDatos.VerificarContrasena(contrasenaIngresada, usuarioEncontrado.ContrasenaHash))
            {
                MostrarError("Usuario o contraseña incorrectos.");
                return;
            }

            // Si eligió un perfil, la cuenta debe pertenecer a ese perfil
            if (!string.IsNullOrEmpty(_perfil) && usuarioEncontrado.Rol != _perfil)
            {
                MostrarError($"Esta cuenta no es de tipo {_perfil}.");
                return;
            }

            // Según el rol, entra al panel de administrador o al espacio del turista
            Page paginaInicial = usuarioEncontrado.Rol == "Administrador"
                ? new MainPage(usuarioEncontrado.NombreUsuario)
                : new TuristaPage(usuarioEncontrado.NombreUsuario);

            // Reemplazamos la página raíz de la ventana para impedir volver al Login con "Atrás"
            if (Window != null)
            {
                var nuevaNavegacion = new NavigationPage(paginaInicial)
                {
                    BarBackgroundColor = Color.FromArgb("#DCE9E2"),
                    BarTextColor = Color.FromArgb("#514B59")
                };
                Window.Page = nuevaNavegacion;
            }
        }
        catch (Exception ex)
        {
            MostrarError($"Error al validar credenciales: {ex.Message}");
        }
        finally
        {
            BtnIniciarSesion.IsEnabled = true;
        }
    }

    private void MostrarError(string mensaje)
    {
        LblMensajeError.Text = mensaje;
        LblMensajeError.IsVisible = true;
    }
}