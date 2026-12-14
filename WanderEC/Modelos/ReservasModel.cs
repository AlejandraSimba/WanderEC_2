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
}