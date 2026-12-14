using SQLite;

namespace WanderEC.Modelos;

// Tabla para simular y guardar presupuestos de viaje
[Table("CotizacionesModel")]
public class CotizacionesModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Destino { get; set; } = string.Empty;

    public int Dias { get; set; }

    public int Viajeros { get; set; }

    [NotNull]
    public string TipoPaquete { get; set; } = string.Empty;

    // Si es true, aplica un recargo/aporte para compensación de huella de carbono
    public bool Ecoturismo { get; set; }

    public decimal Total { get; set; }
}