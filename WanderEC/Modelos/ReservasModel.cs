using SQLite;

namespace WanderEC.Modelos;

// Tabla para las reservas confirmadas por los turistas
[Table("ReservasModel")]
public class ReservasModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Destino { get; set; } = string.Empty;

    public int Dias { get; set; }

    public int NumeroPersonas { get; set; }

    // Económico, Equilibrado o Sostenible
    [NotNull]
    public string TipoPaquete { get; set; } = string.Empty;

    public decimal TotalEstimado { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaCreacion { get; set; }

    // Pendiente, Confirmada o Cancelada
    public string Estado { get; set; } = "Pendiente";

    // Usuario dueño de la reserva; vacío si la creó el administrador
    public string NombreUsuario { get; set; } = string.Empty;

    // Datos del cliente copiados al momento de reservar, para que el admin los vea
    public string NombreCliente { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    // Textos para las tarjetas; no son columnas de la base de datos
    [Ignore]
    public string ClienteTexto => string.IsNullOrWhiteSpace(NombreCliente)
        ? "Cliente: sin cliente asignado"
        : $"Cliente: {NombreCliente}";

    [Ignore]
    public string ContactoTexto
    {
        get
        {
            var partes = new List<string>();
            if (!string.IsNullOrWhiteSpace(Correo)) partes.Add(Correo);
            if (!string.IsNullOrWhiteSpace(Telefono)) partes.Add($"Tel. {Telefono}");
            return string.Join(" · ", partes);
        }
    }

    [Ignore]
    public bool TieneContacto => !string.IsNullOrWhiteSpace(ContactoTexto);

    [Ignore]
    public string EstadoTexto => string.IsNullOrWhiteSpace(Estado) ? "Estado: Pendiente" : $"Estado: {Estado}";
}