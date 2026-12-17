using SQLite;

namespace WanderEC.Modelos;

// Tabla exclusiva para la autenticación del sistema (Login)
[Table("Usuario")]
public class Usuario
{
    // Clave primaria que se incrementa automáticamente al insertar
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Unique evita que existan dos usuarios con el mismo nombre de acceso
    [Unique, NotNull]
    public string NombreUsuario { get; set; } = string.Empty;

    // Almacena el hash PBKDF2 y la sal separados por punto (nunca texto plano)
    [NotNull]
    public string ContrasenaHash { get; set; } = string.Empty;

    // Define el perfil: "Administrador" o "Turista"
    public string Rol { get; set; } = "Turista";
}
