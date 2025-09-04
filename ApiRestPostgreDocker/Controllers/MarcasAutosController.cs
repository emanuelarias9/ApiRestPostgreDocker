using ApiRestPostgreDocker.Context;
using ApiRestPostgreDocker.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ApiRestPostgreDocker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcasAutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MarcasAutosController(AppDbContext context)
        {
            _context = context;
        }

        //obtener todas las marcas de autos desde la base de datos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MarcasAutos>>> GetMarcasAutos()
        {
            return await _context.MarcasAutos.ToListAsync();
        }
    }
}