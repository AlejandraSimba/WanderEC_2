
using WanderEC.Datos;
using WanderEC.Modelos;

namespace WanderEC;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    // Se ejecuta al inicializar la página para asegurar que la BD y el usuario admin existan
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

            // Reemplazamos la página raíz de la ventana para impedir volver al Login con "Atrás"
            if (Window != null)
            {
                var nuevaNavegacion = new NavigationPage(new MainPage(usuarioEncontrado.NombreUsuario))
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
