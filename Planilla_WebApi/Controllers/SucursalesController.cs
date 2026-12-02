using Microsoft.AspNetCore.Mvc;
using Planilla_WebApi.Services;
using Microsoft.EntityFrameworkCore;
using Planilla_WebApi.Conexiones;
using Planilla_WebApi.Modelos;

namespace Planilla_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SucursalesController : Controller
    {
        private readonly AppDbContext _context;
        public SucursalesController(AppDbContext context)
        {
            _context = context;
        }

        // hhtpget para obtener las sucursales
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sucursales>>> GetSucursales()
        {
            // Sucursales que se listan siempre, configurables en appsettings.json: Reglas:Sucursales:SucursalesExtra
            int[] extra = Configuracion.Reglas.Sucursales.SucursalesExtra!;
            // Crear una lista de sucursales
            var sucursales = await _context.Sucursales
                .Where(o => o.Ver == true && o.Propio == true || extra.Contains(o.Id))
                .OrderBy(o => o.Id)
                .ToListAsync();
            // Retornar la lista de sucursales
            return sucursales;
        }
    }
}
