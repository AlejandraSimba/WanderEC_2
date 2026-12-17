using System.Security.Cryptography;
using SQLite;
using WanderEC.Modelos;

namespace WanderEC.Datos;

public static class BaseDatos
{
    // Conexión única compartida durante el ciclo de vida de la app
    private static SQLiteAsyncConnection? _conexion;

    // Bandera para asegurar que la inicialización ocurra una sola vez
    private static bool _inicializada = false;

    /// <summary>
    /// Devuelve la conexión lista para usar, creando el archivo y las tablas si no existen.
    /// </summary>
    public static async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
    {
        if (_conexion == null)
        {
            // AppDataDirectory es la carpeta privada y segura del dispositivo (Android/Windows)
            string rutaDb = Path.Combine(FileSystem.AppDataDirectory, "wanderec.db3");
            _conexion = new SQLiteAsyncConnection(rutaDb);
        }

        if (!_inicializada)
        {
            // Creamos todas las tablas antes de permitir cualquier consulta
            await _conexion.CreateTableAsync<Usuario>();
            await _conexion.CreateTableAsync<UsuariosModel>();
            await _conexion.CreateTableAsync<DestinosModel>();
            await _conexion.CreateTableAsync<ReservasModel>();
            await _conexion.CreateTableAsync<CotizacionesModel>();

            // Insertamos datos iniciales solo si las tablas están vacías
            await SembrarDatosInicialesAsync(_conexion);

            _inicializada = true;
        }

        return _conexion;
    }

    /// <summary>
    /// Genera un hash seguro PBKDF2 con una sal aleatoria de 16 bytes.
    /// </summary>
    public static string GenerarHashContrasena(string contrasenaPlana)
    {
        // La sal aleatoria evita ataques de diccionario (Rainbow Tables)
        byte[] sal = RandomNumberGenerator.GetBytes(16);

        // Derivamos una clave de 32 bytes usando SHA256 y 100,000 iteraciones
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            contrasenaPlana,
            sal,
            100_000,
            HashAlgorithmName.SHA256,
            32);

        // Guardamos ambos valores en Base64 separados por un punto
        return $"{Convert.ToBase64String(sal)}.{Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// Verifica si una contraseña ingresada coincide con el hash almacenado.
    /// </summary>
    public static bool VerificarContrasena(string contrasenaPlana, string hashAlmacenado)
    {
        var partes = hashAlmacenado.Split('.');
        if (partes.Length != 2) return false;

        byte[] sal = Convert.FromBase64String(partes[0]);
        byte[] hashOriginal = Convert.FromBase64String(partes[1]);

        // Recalculamos el hash usando exactamente la misma sal guardada
        byte[] hashPrueba = Rfc2898DeriveBytes.Pbkdf2(
            contrasenaPlana,
            sal,
            100_000,
            HashAlgorithmName.SHA256,
            32);

        // Comparación segura contra ataques de tiempo
        return CryptographicOperations.FixedTimeEquals(hashOriginal, hashPrueba);
    }

    /// <summary>
    /// Carga los usuarios de acceso y 3 registros de ejemplo por módulo en el primer arranque.
    /// </summary>
    private static async Task SembrarDatosInicialesAsync(SQLiteAsyncConnection db)
    {
        // 1. Usuarios de acceso (Login) con su rol
        var admin = await db.Table<Usuario>().Where(u => u.NombreUsuario == "admin").FirstOrDefaultAsync();
        if (admin == null)
        {
            await db.InsertAsync(new Usuario
            {
                NombreUsuario = "admin",
                ContrasenaHash = GenerarHashContrasena("Admin123"),
                Rol = "Administrador"
            });
        }
        else if (admin.Rol != "Administrador")
        {
            // Corrige el admin que ya existía antes de agregar el rol
            admin.Rol = "Administrador";
            await db.UpdateAsync(admin);
        }

        // Turista de prueba para poder probar el otro perfil
        var turista = await db.Table<Usuario>().Where(u => u.NombreUsuario == "turista").FirstOrDefaultAsync();
        if (turista == null)
        {
            await db.InsertAsync(new Usuario
            {
                NombreUsuario = "turista",
                ContrasenaHash = GenerarHashContrasena("Turista123"),
                Rol = "Turista"
            });
        }

        // 2. Módulo Usuarios (3 ejemplos)
        if (await db.Table<UsuariosModel>().CountAsync() == 0)
        {
            await db.InsertAllAsync(new List<UsuariosModel>
            {
                new() { Nombre = "Carlos Mendoza", Correo = "carlos@wanderec.ec", Contrasena = GenerarHashContrasena("Clave123"), Activo = true },
                new() { Nombre = "Sofía Villacís", Correo = "sofia@wanderec.ec", Contrasena = GenerarHashContrasena("Clave123"), Activo = true },
                new() { Nombre = "Mateo Guamán", Correo = "mateo@wanderec.ec", Contrasena = GenerarHashContrasena("Clave123"), Activo = false }
            });
        }

        // 3. Módulo Destinos (3 ejemplos)
        if (await db.Table<DestinosModel>().CountAsync() == 0)
        {
            await db.InsertAllAsync(new List<DestinosModel>
            {
                new() { Nombre = "Islas Galápagos", Region = "Galápagos", Descripcion = "Archipiélago volcánico con fauna única en el mundo.", PrecioBase = 180.00m, Ecoturismo = true },
                new() { Nombre = "Baños de Agua Santa", Region = "Sierra", Descripcion = "Aventura, cascadas y aguas termales al pie del Tungurahua.", PrecioBase = 65.00m, Ecoturismo = true },
                new() { Nombre = "Montañita", Region = "Costa", Descripcion = "Playas ideales para el surf y gastronomía costera.", PrecioBase = 55.00m, Ecoturismo = false }
            });
        }

        // 4. Módulo Reservas (3 ejemplos)
        if (await db.Table<ReservasModel>().CountAsync() == 0)
        {
            await db.InsertAllAsync(new List<ReservasModel>
            {
                new() { Destino = "Islas Galápagos", Dias = 4, NumeroPersonas = 2, TipoPaquete = "Sostenible", TotalEstimado = 1656.00m, FechaInicio = DateTime.Today.AddDays(15), FechaCreacion = DateTime.Now },
                new() { Destino = "Baños de Agua Santa", Dias = 3, NumeroPersonas = 4, TipoPaquete = "Equilibrado", TotalEstimado = 780.00m, FechaInicio = DateTime.Today.AddDays(7), FechaCreacion = DateTime.Now },
                new() { Destino = "Montañita", Dias = 2, NumeroPersonas = 1, TipoPaquete = "Económico", TotalEstimado = 99.00m, FechaInicio = DateTime.Today.AddDays(20), FechaCreacion = DateTime.Now }
            });
        }

        // 5. Módulo Cotizaciones (3 ejemplos)
        if (await db.Table<CotizacionesModel>().CountAsync() == 0)
        {
            await db.InsertAllAsync(new List<CotizacionesModel>
            {
                new() { Destino = "Islas Galápagos", Dias = 5, Viajeros = 2, TipoPaquete = "Sostenible", Ecoturismo = true, Total = 2173.50m },
                new() { Destino = "Baños de Agua Santa", Dias = 2, Viajeros = 3, TipoPaquete = "Económico", Ecoturismo = false, Total = 351.00m },
                new() { Destino = "Montañita", Dias = 4, Viajeros = 2, TipoPaquete = "Equilibrado", Ecoturismo = true, Total = 462.00m }
            });
        }
    }
}