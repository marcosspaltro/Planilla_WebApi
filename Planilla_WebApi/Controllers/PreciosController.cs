using Microsoft.AspNetCore.Http;
using Planilla_WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Planilla_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreciosController : ControllerBase
    {
        public PreciosController(IConfiguration configuration, IUserService userService)
        {
        }


        //   GET: api/<Precios>
        [HttpGet(Name = "GetPrecios")]
        public IList<Modelos.Precios> Get(int sucursal)
        {
            Conexiones.dbPrecios datos = new Conexiones.dbPrecios();

            if (sucursal > Configuracion.Reglas.Sucursales.DesplazamientoFranquicia) { sucursal -= Configuracion.Reglas.Sucursales.DesplazamientoFranquicia; }
            return datos.Precios(sucursal);
        }
    }
}
