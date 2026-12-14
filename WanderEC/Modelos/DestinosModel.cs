using SQLite;

namespace WanderEC.Modelos;

// Tabla para los destinos turísticos de las 4 regiones de Ecuador
[Table("DestinosModel")]
public class DestinosModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Nombre { get; set; } = string.Empty;

    // Costa, Sierra, Oriente o Galápagos
    [NotNull]
    public string Region { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    // Precio base por día y por persona
    public decimal PrecioBase { get; set; }

    // Indica si el destino cuenta con certificación de bajo impacto ambiental
    public bool Ecoturismo { get; set; }
}