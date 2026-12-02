using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Planilla_WebApi.Conexiones;
using Planilla_WebApi.Modelos;
using Planilla_WebApi.Services;


namespace Planilla_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        public PedidosController(IConfiguration configuration, IUserService userService)
        {            
        }


        //   GET: api/<Pedidos>
        [HttpGet(Name = "GetPedidos")]
        public IList<Modelos.Pedidos> Get(int sucursal)
        {
            Conexiones.dbPedidos datos = new Conexiones.dbPedidos();

            if (sucursal > Configuracion.Reglas.Sucursales.DesplazamientoFranquicia) { sucursal -= Configuracion.Reglas.Sucursales.DesplazamientoFranquicia; }
            return datos.Pedidoss(sucursal);
        }

        [HttpGet("{sucursal}/{Prod}")]
        public IList<Modelos.Pedidos> Get(int sucursal, int Prod)
        {
            Conexiones.dbPedidos datos = new Conexiones.dbPedidos();

            if (sucursal > Configuracion.Reglas.Sucursales.DesplazamientoFranquicia) { sucursal -= Configuracion.Reglas.Sucursales.DesplazamientoFranquicia; }
            return datos.Detalle_Pedidos(sucursal, Prod);
        }

        //   POST: api/Pedidos
        [HttpPost(Name = "PostPedidos"), Authorize]
        public ActionResult POST([FromBody] Pedidos_sub s)
        {
            Conexiones.dbPedidos datos = new Conexiones.dbPedidos();

            // Validar el modelo recibido
            if (!ModelState.IsValid)
            {
                datos.escribirLog("Modelo invalido");
                return BadRequest(ModelState);

            }
            try
            {
                datos.Agregar_registro(s.suc, s.id_prod, s.kilos);
            }
            catch (Exception e)
            {
                return BadRequest("Algo paso");
            }


            if (datos.Id > 0)
            {
                return Ok(datos.Id);
            }
            else
            {

                return BadRequest("Algo paso");
            }

        }

        // Implementar el borrado
        [HttpDelete("{id}"), Authorize]
        public ActionResult Delete(int id)
        {
            Conexiones.dbPedidos datos = new Conexiones.dbPedidos();
            if (!RestriccionSucursal.PuedeUsar(HttpContext, RestriccionSucursal.SucursalDeRegistro(RestriccionSucursal.SqlPedido, id)))
            {
                return StatusCode(StatusCodes.Status403Forbidden, RestriccionSucursal.Mensaje);
            }
            if (RestriccionFecha.EsSucursal(HttpContext))
            {
                DateTime? fechaGuardada = datos.FechaPedido(id);
                if (fechaGuardada != null && !RestriccionFecha.FechaPermitida(HttpContext, fechaGuardada.Value))
                {
                    return BadRequest(RestriccionFecha.Mensaje);
                }
            }

            bool borrado = datos.BorrarPedido(id);

            if (borrado)
                return Ok($"Pedido con id {id} borrado correctamente.");
            else
                return NotFound($"No se encontró el pedido con id {id} o no se pudo borrar.");
        }

        [HttpDelete("{sucursal}/{producto}"), Authorize]
        public ActionResult Delete(int sucursal, int producto)
        {
            Conexiones.dbPedidos datos = new Conexiones.dbPedidos();
            bool borrado = datos.BorrarPedido(sucursal, producto);

            if (borrado)
                return Ok($"Pedido del producto {producto} en la sucursal {sucursal} borrado correctamente para la fecha actual.");
            else
                return NotFound($"No se encontró el pedido del producto {producto} en la sucursal {sucursal} para la fecha actual o no se pudo borrar.");
        }
    }
}