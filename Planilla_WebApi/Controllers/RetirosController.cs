using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Planilla_WebApi.Services;
using Planilla_WebApi.Conexiones;
using Planilla_WebApi.Modelos;
using Planilla_WebApi.Services;

namespace Planilla_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetirosController : ControllerBase
    {
        dbRetiros retiros = new dbRetiros();
        private readonly string _conexion;

        public RetirosController(IConfiguration configuration)
        {
            _conexion = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        // GET Listado de tipo de retiros
        [HttpGet("Tipos_Retiro", Name = "Tipo_Retiros")]
        public IList<TipoRetiro> GetTipoRetiros()
        {
            return retiros.GetTipoRetiros();
        }

        // GET Listado de retiros de la semana en la sucursal seleccionada
        [HttpGet("Retiros_Semana", Name = "Retiros_Semana")]
        public IList<Retiro> GetRetirosSemana(int sucursal, DateTime semana)
        {
            dbRetiros datos = new dbRetiros();
            return datos.Retiros_Semana(sucursal, semana);

        }

        // GET Resumen por empleado de la semana (sueldo, retiro, saldos, franco, aguinaldo).
        // Lo ven todos. Solo los niveles de Reglas:Empleados:NivelesEligenSucursalResumen
        // (appsettings.json) pueden pedir otra sucursal; los demás, solo la propia.
        // GET api/Retiros/Resumen?sucursal=1&semana=2026-11-30
        [HttpGet("Resumen", Name = "Resumen_Retiros"), Authorize]
        public ActionResult<IList<Resumen_Retiro>> GetResumen(int sucursal, DateTime semana)
        {
            var datos = RestriccionFecha.DatosUsuario(HttpContext);
            if (datos == null)
            {
                return Forbid();
            }
            if (!EligeSucursal(datos.Value.Nivel) && !RestriccionSucursal.MismaSucursal(sucursal, datos.Value.Sucursal))
            {
                return Forbid();
            }
            if (sucursal <= 0)
            {
                return BadRequest("Falta la sucursal");
            }

            try
            {
                return Ok(new dbResumenRetiros(_conexion).Resumen(sucursal, semana));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest("No se pudo armar el resumen");
            }
        }

        // GET Si el usuario puede elegir la sucursal del resumen, y cuál es la suya.
        // GET api/Retiros/Resumen_Permisos
        [HttpGet("Resumen_Permisos", Name = "Resumen_Permisos"), Authorize]
        public ActionResult GetResumenPermisos()
        {
            var datos = RestriccionFecha.DatosUsuario(HttpContext);
            if (datos == null)
            {
                return Forbid();
            }
            return Ok(new { eligeSucursal = EligeSucursal(datos.Value.Nivel), sucursal = datos.Value.Sucursal });
        }

        private static bool EligeSucursal(int nivel)
        {
            return Configuracion.Reglas.Empleados.NivelesEligenSucursalResumen!.Contains(nivel);
        }

        // GET Listado de empleados con opcinal de nombre a buscar
        // Sin sucursal (?nombre=...) busca en todas: las sucursales la usan para cargar retiros
        // de empleados de otra sucursal. Solo devuelve número, nombre, alta y sucursal.
        [HttpGet("Empleados", Name = "Empleados"), SinRestriccionSucursal]
        public IList<Empleado> GetEmpleados(int sucursal, string? nombre)
        {
            dbRetiros datos = new dbRetiros();
            return datos.Empleados(sucursal, nombre);
        }

        // POST: api/Retiros
        [HttpPost(Name = "PostRetiros"), Authorize]
        public ActionResult POST([FromBody] Retiro s)
        {
            dbRetiros datos = new dbRetiros();
            // Validar el modelo recibido
            if (!ModelState.IsValid)
            {
                //datos.escribirLog("Modelo invalido");
                return BadRequest(ModelState);
            }
            try
            {
                datos.Agregar(s);
            }
            catch (Exception e)
            {
                return BadRequest("Algo paso");
            }
            return Ok(200);
        }

    }
}
