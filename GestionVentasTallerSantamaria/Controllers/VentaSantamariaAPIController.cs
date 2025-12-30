using GestionVentasTallerSantamaria.Data;
using GestionVentasTallerSantamaria.Models.Entidad;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionVentasTallerSantamaria.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class VentaSantamariaAPIController : Controller
        {
            private readonly GestionVentasTallerSantamariaContext _context;
            public VentaSantamariaAPIController(GestionVentasTallerSantamariaContext context)
            {
                _context = context;
            }
            //Get: api/ProductoApi

            [HttpGet]
            public async Task<ActionResult<IEnumerable<VentaSantamaria>>> GetVentas()
            {
                return await _context.VentaSantamaria.ToListAsync();
            }

            //Get: api/OperacionesApi/5

            [HttpGet("{id}")]
            public async Task<ActionResult<VentaSantamaria>> GetVentas(int id)
            {
                var entidad = await _context.VentaSantamaria.FindAsync(id);
                if (entidad == null)
                {
                    return NotFound();
                }
                return entidad;

            }

            //Post:api/ProductoAPI
            [HttpPost]
            public async Task<ActionResult<VentaSantamaria>> PostVentas(VentaSantamaria entidad)
            {
                _context.VentaSantamaria.Add(entidad);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetVentas), new { id = entidad.idVentaSantamaria }, entidad);
            }

            //Put : api/ProductoAPI/5
            [HttpPut("{id}")]
            public async Task<IActionResult> PutVentas(int id, VentaSantamaria entidad)
            {
                if (id != entidad.idVentaSantamaria)
                {
                    return BadRequest();

                }
                _context.Entry(entidad).State = EntityState.Modified;
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.VentaSantamaria.Any(e => e.idVentaSantamaria == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }

                }
                return NoContent();
            }

            //Delete: api/ProductoApi/5
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteVentas(int id)
            {
                var entidad = await _context.VentaSantamaria.FindAsync(id);
                if (entidad == null)
                    return NotFound();
                _context.VentaSantamaria.Remove(entidad);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
    }

