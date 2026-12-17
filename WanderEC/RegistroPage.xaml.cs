using WanderEC.Datos;
using WanderEC.Modelos;

namespace WanderEC;

public partial class RegistroPage : ContentPage
{
    public RegistroPage()
    {
        InitializeComponent();
    }

    private async void OnRegistrarClicked(object? sender, EventArgs e)
    {
        LblMensajeError.IsVisible = false;

        string nombre = TxtNombre.Text?.Trim() ?? string.Empty;
        string correo = TxtCorreo.Text?.Trim() ?? string.Empty;
        string telefono = TxtTelefono.Text?.Trim() ?? string.Empty;
        string usuario = TxtUsuario.Text?.Trim() ?? string.Empty;
        string contrasena = TxtContrasena.Text ?? string.Empty;
        string confirmar = TxtConfirmar.Text ?? string.Empty;

        // Validaciones antes de tocar la base de datos
        if (string.IsNullOrWhiteSpace(nombre))
        {
            MostrarError("Debe ingresar su nombre.");
            return;
        }

        if (!correo.Contains('@') || !correo.Contains('.'))
        {
            MostrarError("Ingrese un correo válido.");
            return;
        }

        if (telefono.Count(char.IsDigit) < 7)
        {
            MostrarError("Ingrese un teléfono válido (mínimo 7 números).");
            return;
        }

        if (usuario.Length < 3 || usuario.Contains(' '))
        {
            MostrarError("El usuario debe tener al menos 3 caracteres y no puede tener espacios.");
            return;
        }

        if (contrasena.Length < 6)
        {
            MostrarError("La contraseña debe tener al menos 6 caracteres.");
            return;
        }

        if (contrasena != confirmar)
        {
            MostrarError("Las contraseñas no coinciden.");
            return;
        }

        try
        {
            BtnRegistrar.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            // Verificamos que el nombre de usuario no esté ocupado
            var existente = await db.Table<Usuario>()
                .Where(u => u.NombreUsuario == usuario)
                .FirstOrDefaultAsync();

            if (existente != null)
            {
                MostrarError("Ese nombre de usuario ya existe. Elige otro.");
                return;
            }

            // Verificamos que el correo no esté registrado
            var correoExistente = await db.Table<UsuariosModel>()
                .Where(u => u.Correo == correo)
                .FirstOrDefaultAsync();

            if (correoExistente != null)
            {
                MostrarError("Ese correo ya está registrado.");
                return;
            }

            string hash = BaseDatos.GenerarHashContrasena(contrasena);

            // 1. Cuenta de acceso (Login) con rol Turista
            await db.InsertAsync(new Usuario
            {
                NombreUsuario = usuario,
                ContrasenaHash = hash,
                Rol = "Turista"
            });

            // 2. Registro en el módulo de Usuarios, enlazado por NombreUsuario
            await db.InsertAsync(new UsuariosModel
            {
                Nombre = nombre,
                Correo = correo,
                Telefono = telefono,
                NombreUsuario = usuario,
                Contrasena = hash,
                Activo = true
            });

            await DisplayAlertAsync("¡Listo!", "Tu cuenta fue creada. Ya puedes iniciar sesión.", "Aceptar");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            MostrarError($"Error al crear la cuenta: {ex.Message}");
        }
        finally
        {
            BtnRegistrar.IsEnabled = true;
        }
    }

    private void MostrarError(string mensaje)
    {
        LblMensajeError.Text = mensaje;
        LblMensajeError.IsVisible = true;
    }
}