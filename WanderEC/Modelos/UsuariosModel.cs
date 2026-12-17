using SQLite;

namespace WanderEC.Modelos;

// Tabla para el módulo de gestión de usuarios del sistema
[Table("UsuariosModel")]
public class UsuariosModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Nombre { get; set; } = string.Empty;

    [NotNull]
    public string Correo { get; set; } = string.Empty;

    // Se guardará siempre encriptada con hash + sal
    [NotNull]
    public string Contrasena { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    // Teléfono de contacto del cliente
    public string Telefono { get; set; } = string.Empty;

    // Nombre de acceso con el que inicia sesión; enlaza este registro con la tabla Usuario
    public string NombreUsuario { get; set; } = string.Empty;
}