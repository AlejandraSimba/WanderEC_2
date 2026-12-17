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

    // Usuario dueño de la cotización; vacío si la creó el administrador
    public string NombreUsuario { get; set; } = string.Empty;

    // Datos del cliente copiados al momento de guardar, para que el admin los vea
    public string NombreCliente { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    // Textos para la tarjeta del admin; no son columnas de la base de datos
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
}