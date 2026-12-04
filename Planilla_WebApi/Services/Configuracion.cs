namespace Planilla_WebApi.Services
{
    /// <summary>
    /// Valores que antes estaban fijos en el código y ahora se leen de appsettings.json.
    /// Se cargan una vez al iniciar la API (ver Program.cs).
    /// Si una clave falta en appsettings.json se usa el valor de abajo, que es el que
    /// tenía el código antes, así que el comportamiento por defecto no cambia.
    /// </summary>
    public static class Configuracion
    {
        /// <summary>Cadena de conexión (ConnectionStrings:DefaultConnection).</summary>
        public static string Conexion { get; private set; } = "";

        /// <summary>Sección "Reglas" de appsettings.json.</summary>
        public static Reglas Reglas { get; private set; } = new();

        public static void Cargar(IConfiguration config)
        {
            Conexion = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Falta ConnectionStrings:DefaultConnection en appsettings.json");

            // Se crea vacía y se completa después: si las listas tuvieran valores iniciales,
            // el binder de .NET agregaría los de appsettings a continuación en vez de reemplazarlos.
            var reglas = new Reglas();
            config.GetSection("Reglas").Bind(reglas);
            reglas.CompletarFaltantes();
            Reglas = reglas;
        }
    }

    public class Reglas
    {
        public ReglasFranquicia Franquicia { get; set; } = new();
        public ReglasEmpleados Empleados { get; set; } = new();
        public ReglasProductos Productos { get; set; } = new();
        public ReglasSucursales Sucursales { get; set; } = new();
        public ReglasPedidos Pedidos { get; set; } = new();
        public ReglasStockDiario StockDiario { get; set; } = new();
        public ReglasSebo Sebo { get; set; } = new();
        public ReglasAnalisis Analisis { get; set; } = new();
        public ReglasSesion Sesion { get; set; } = new();
        public ReglasCargaSucursal CargaSucursal { get; set; } = new();
        public ReglasIdempotencia Idempotencia { get; set; } = new();
        public ReglasServidor Servidor { get; set; } = new();

        internal void CompletarFaltantes()
        {
            Franquicia ??= new();
            Empleados ??= new();
            Productos ??= new();
            Sucursales ??= new();
            Pedidos ??= new();
            StockDiario ??= new();
            Sebo ??= new();
            Analisis ??= new();
            Sesion ??= new();
            CargaSucursal ??= new();
            Idempotencia ??= new();
            Servidor ??= new();

            Empleados.ResumenTiposNoRetiro ??= new[] { 4, 5, 40 };
            Empleados.ResumenTiposSueldo ??= new[] { 1 };
            Empleados.ResumenTiposDescuento ??= new[] { 6 };
            Empleados.NivelesEligenSucursalResumen ??= new[] { 10, 100 };
            Franquicia.SueldosTiposRetiroExcluidos ??= new[] { 2, 5, 6, 10, 12 };
            Franquicia.InsumosTiposProducto ??= new[] { 8, 9, 10 };
            Productos.PreciosTiposExcluidos ??= new[] { 5, 7, 8, 9, 10, 13 };
            Productos.VentasProductosExcluidos ??= new[] { 347, 349, 350, 353, 401, 402 };
            Sucursales.SucursalesExtra ??= new[] { 6002 };
            Sucursales.UsuariosVenTodas ??= new[] { "Nicolas" };
            Sebo.Productos ??= new[] { 401, 402 };
        }
    }

    public class ReglasFranquicia
    {
        /// <summary>Tipos de retiro (dbEmpleados.dbo.Retiros.Tipo) que no se cuentan en Sueldos.</summary>
        public int[]? SueldosTiposRetiroExcluidos { get; set; }

        /// <summary>Hora del domingo hasta la que se toman los retiros en Sueldos.</summary>
        public int SueldosHoraCierreSemana { get; set; } = 21;

        /// <summary>Tipos de producto (Id_Tipo) que se cuentan como Insumos.</summary>
        public int[]? InsumosTiposProducto { get; set; }
    }

    public class ReglasEmpleados
    {
        /// <summary>Hora del domingo hasta la que se listan los retiros de la semana.</summary>
        public int RetirosHoraCierreSemana { get; set; } = 20;

        /// <summary>Sucursal cuyos empleados aparecen en todas las sucursales.</summary>
        public int SucursalComun { get; set; } = 100;

        /// <summary>Al listar todos los empleados (sucursal 0) solo se muestran sucursales menores a este número.</summary>
        public int SucursalMaxima { get; set; } = 1000;

        /// <summary>
        /// Niveles de usuario que pueden elegir la sucursal en el resumen por empleado de Retiros.
        /// Los demás ven solo el resumen de su propia sucursal.
        /// </summary>
        public int[]? NivelesEligenSucursalResumen { get; set; }

        /// <summary>
        /// Tipos de retiro que no entran en el resumen por empleado (aguinaldo 4 y 40, vacaciones 5).
        /// </summary>
        public int[]? ResumenTiposNoRetiro { get; set; }

        /// <summary>
        /// Tipos de retiro de sueldo (1): son el "Retiro" que se resta del sueldo para el saldo.
        /// Los demás (franco, feriado trabajado, bono, etc.) son extras y no entran en el saldo.
        /// </summary>
        public int[]? ResumenTiposSueldo { get; set; }

        /// <summary>
        /// Tipos que ya van en la columna Descuentos (6, el que carga el programa Retiros); no se cuentan como extras.
        /// </summary>
        public int[]? ResumenTiposDescuento { get; set; }

        /// <summary>
        /// El sueldo de sp_Retiros es mensual y cobran por semana: en el resumen se muestra
        /// mensual * ResumenSueldoDiasSemana / ResumenSueldoDiasMes (7/30).
        /// El franco es el valor de un día: mensual / ResumenSueldoDiasMes.
        /// </summary>
        public double ResumenSueldoDiasSemana { get; set; } = 7;
        public double ResumenSueldoDiasMes { get; set; } = 30;
    }

    public class ReglasProductos
    {
        /// <summary>Precios: solo productos con Id mayor a este.</summary>
        public int PreciosIdMayorA { get; set; } = 17;

        /// <summary>Precios: tipos de producto que no se muestran.</summary>
        public int[]? PreciosTiposExcluidos { get; set; }

        /// <summary>Carga de ventas por tipo: productos que no se muestran.</summary>
        public int[]? VentasProductosExcluidos { get; set; }

        /// <summary>A la picada: tipo de producto que se lista.</summary>
        public int APicadaTipo { get; set; } = 1;
    }

    public class ReglasSucursales
    {
        /// <summary>Sucursales que se listan aunque no sean propias o no estén visibles.</summary>
        public int[]? SucursalesExtra { get; set; }

        /// <summary>Los usuarios de franquicia usan el número de sucursal más este valor (ej. 1010 = sucursal 10).</summary>
        public int DesplazamientoFranquicia { get; set; } = 1000;

        /// <summary>
        /// Usuarios que ven todas las sucursales aunque tengan nivel de sucursal o de franquicia
        /// (por ejemplo los administradores que entran a la consulta de franquicia).
        /// </summary>
        public string[]? UsuariosVenTodas { get; set; }
    }

    public class ReglasPedidos
    {
        /// <summary>Producto que muestra como stock la suma de los productos con Id menor a StockSumaHastaProducto.</summary>
        public int ProductoStockSumado { get; set; } = 1;

        public int StockSumaHastaProducto { get; set; } = 100;
    }

    public class ReglasStockDiario
    {
        /// <summary>Rango de Id de producto que se suma como Pollo; el resto se suma como Carne.</summary>
        public int PolloDesde { get; set; } = 300;
        public int PolloHasta { get; set; } = 399;
    }

    public class ReglasSebo
    {
        /// <summary>Productos que se cargan en Sebo.</summary>
        public int[]? Productos { get; set; }

        /// <summary>Sebero que se graba en CargaSebo.Id_Seberos.</summary>
        public int IdSebero { get; set; } = 103;
    }

    public class ReglasAnalisis
    {
        /// <summary>Ventas anuales: primer año que se muestra.</summary>
        public int VentasAnualesDesde { get; set; } = 2002;

        /// <summary>Cantidad que se pasa a sp_Analisis (@Cant).</summary>
        public int CantidadSemanas { get; set; } = 9;
    }

    public class ReglasSesion
    {
        /// <summary>Días que dura el token de acceso (JWT).</summary>
        public int DiasToken { get; set; } = 10;

        /// <summary>Días que dura el refresh token.</summary>
        public int DiasRefreshToken { get; set; } = 3;
    }

    public class ReglasCargaSucursal
    {
        /// <summary>Nivel de usuario que corresponde a una sucursal (solo puede cargar el día de hoy).</summary>
        public int NivelSucursal { get; set; } = 1;

        /// <summary>Días hacia atrás que se acepta un envío diferido de la carga sin conexión.</summary>
        public int DiasMaximosEnvioDiferido { get; set; } = 3;

        /// <summary>Minutos que se guarda en memoria el nivel de cada usuario.</summary>
        public int MinutosCacheNivel { get; set; } = 10;
    }

    public class ReglasIdempotencia
    {
        /// <summary>Minutos tras los cuales un envío "en proceso" se considera abandonado.</summary>
        public int MinutosEnProceso { get; set; } = 2;

        /// <summary>Días que se guardan las claves de envíos ya procesados.</summary>
        public int DiasRetencion { get; set; } = 30;
    }

    public class ReglasServidor
    {
        public int PuertoHttp { get; set; } = 5056;
        public int PuertoHttps { get; set; } = 7056;
    }
}
