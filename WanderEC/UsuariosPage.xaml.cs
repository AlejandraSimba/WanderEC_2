using WanderEC.Datos;

using WanderEC.Modelos;

namespace WanderEC;

public partial class UsuariosPage : ContentPage

{

    // Guarda el registro que se está editando; si es null, estamos creando uno nuevo

    private UsuariosModel? _usuarioEnEdicion;

    // Lista en memoria con todos los usuarios para filtrar rápidamente al buscar

    private List<UsuariosModel> _todosLosUsuarios = new();

    public UsuariosPage()

    {

        InitializeComponent();

    }

    protected override async void OnAppearing()

    {

        base.OnAppearing();

        await CargarUsuariosAsync();

    }

    /// <summary>

    /// Consulta todos los registros de UsuariosModel en SQLite y actualiza la vista.

    /// </summary>

    private async Task CargarUsuariosAsync()

    {

        try

        {

            var db = await BaseDatos.ObtenerConexionAsync();

            _todosLosUsuarios = await db.Table<UsuariosModel>()

                .OrderByDescending(u => u.Id)

                .ToListAsync();

            AplicarFiltroBusqueda();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error", $"No se pudieron cargar los usuarios: {ex.Message}", "Aceptar");

        }

    }

    /// <summary>

    /// Filtra la lista cargada según el texto escrito en el buscador.

    /// </summary>

    private void AplicarFiltroBusqueda()

    {

        string texto = SbBuscar.Text?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(texto))

        {

            CvUsuarios.ItemsSource = _todosLosUsuarios;

            return;

        }

        var filtrados = _todosLosUsuarios

            .Where(u =>

                (!string.IsNullOrWhiteSpace(u.Nombre) && u.Nombre.ToLowerInvariant().Contains(texto)) ||

                (!string.IsNullOrWhiteSpace(u.Correo) && u.Correo.ToLowerInvariant().Contains(texto)))

            .ToList();

        CvUsuarios.ItemsSource = filtrados;

    }

    public void OnBuscarTextChanged(object? sender, TextChangedEventArgs e)

    {

        AplicarFiltroBusqueda();

    }

    public async void OnGuardarClicked(object? sender, EventArgs e)

    {

        string nombre = TxtNombre.Text?.Trim() ?? string.Empty;

        string correo = TxtCorreo.Text?.Trim() ?? string.Empty;

        string contrasena = TxtContrasena.Text ?? string.Empty;

        bool activo = SwActivo.IsToggled;

        // 1. Validar campos obligatorios

        if (string.IsNullOrWhiteSpace(nombre))

        {

            await DisplayAlertAsync("Validación", "El nombre es obligatorio.", "Aceptar");

            return;

        }

        if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@') || !correo.Contains('.'))

        {

            await DisplayAlertAsync("Validación", "Ingrese un correo electrónico válido.", "Aceptar");

            return;

        }

        // Al crear un usuario nuevo, la contraseña es obligatoria

        if (_usuarioEnEdicion == null && string.IsNullOrWhiteSpace(contrasena))

        {

            await DisplayAlertAsync("Validación", "La contraseña es obligatoria para un nuevo usuario.", "Aceptar");

            return;

        }

        // Si se escribe una contraseña (en creación o edición), exigimos al menos 6 caracteres

        if (!string.IsNullOrWhiteSpace(contrasena) && contrasena.Length < 6)

        {

            await DisplayAlertAsync("Validación", "La contraseña debe tener al menos 6 caracteres.", "Aceptar");

            return;

        }

        try

        {

            BtnGuardar.IsEnabled = false;

            var db = await BaseDatos.ObtenerConexionAsync();

            if (_usuarioEnEdicion == null)

            {

                // Crear nuevo registro con hash + sal

                var nuevoUsuario = new UsuariosModel

                {

                    Nombre = nombre,

                    Correo = correo,

                    Contrasena = BaseDatos.GenerarHashContrasena(contrasena),

                    Activo = activo

                };

                await db.InsertAsync(nuevoUsuario);

                await DisplayAlertAsync("Éxito", "Usuario registrado correctamente.", "Aceptar");

            }

            else

            {

                // Actualizar registro existente

                _usuarioEnEdicion.Nombre = nombre;

                _usuarioEnEdicion.Correo = correo;

                _usuarioEnEdicion.Activo = activo;

                // Solo recalculamos el hash si el usuario escribió una contraseña nueva

                if (!string.IsNullOrWhiteSpace(contrasena))

                {

                    _usuarioEnEdicion.Contrasena = BaseDatos.GenerarHashContrasena(contrasena);

                }

                await db.UpdateAsync(_usuarioEnEdicion);

                await DisplayAlertAsync("Éxito", "Usuario actualizado correctamente.", "Aceptar");

            }

            LimpiarFormulario();

            await CargarUsuariosAsync();

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo guardar el usuario: {ex.Message}", "Aceptar");

        }

        finally

        {

            BtnGuardar.IsEnabled = true;

        }

    }

    private void OnEditarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: UsuariosModel usuario })

            return;

        // Pasamos los datos del registro seleccionado al formulario

        _usuarioEnEdicion = usuario;

        TxtNombre.Text = usuario.Nombre;

        TxtCorreo.Text = usuario.Correo;

        TxtContrasena.Text = string.Empty;

        SwActivo.IsToggled = usuario.Activo;

        LblTituloFormulario.Text = $"Editando usuario #{usuario.Id}";

        LblEtiquetaContrasena.Text = "Nueva contraseña (opcional, dejar vacío para conservar)";

        BtnGuardar.Text = "Actualizar";

    }

    private async void OnEliminarClicked(object? sender, EventArgs e)

    {

        if (sender is not Button { CommandParameter: UsuariosModel usuario })

            return;

        // Pedimos confirmación explícita antes de borrar

        bool confirmar = await DisplayAlertAsync(

            "Confirmar eliminación",

            $"¿Deseas eliminar a '{usuario.Nombre}'?",

            "Eliminar",

            "Cancelar");

        if (!confirmar) return;

        try

        {

            var db = await BaseDatos.ObtenerConexionAsync();

            await db.DeleteAsync(usuario);

            // Si estábamos editando justo el usuario eliminado, limpiamos el formulario

            if (_usuarioEnEdicion?.Id == usuario.Id)

            {

                LimpiarFormulario();

            }

            await CargarUsuariosAsync();

            await DisplayAlertAsync("Eliminado", "El usuario fue eliminado.", "Aceptar");

        }

        catch (Exception ex)

        {

            await DisplayAlertAsync("Error de base de datos", $"No se pudo eliminar el usuario: {ex.Message}", "Aceptar");

        }

    }

    private void OnLimpiarClicked(object? sender, EventArgs e)

    {

        LimpiarFormulario();

    }

    private void LimpiarFormulario()

    {

        _usuarioEnEdicion = null;

        TxtNombre.Text = string.Empty;

        TxtCorreo.Text = string.Empty;

        TxtContrasena.Text = string.Empty;

        SwActivo.IsToggled = true;

        LblTituloFormulario.Text = "Nuevo usuario";

        LblEtiquetaContrasena.Text = "Contraseña *";

        BtnGuardar.Text = "Guardar";

    }

}
