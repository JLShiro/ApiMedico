using ApiMedico.Contexts;
using ApiMedico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMedico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EspecialidadesController : ControllerBase
    {
        private readonly ApplicationDbContext applicationDbContext;

        public EspecialidadesController(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<List<Especialidades>>> GetEspecialidades()
        {
            return await applicationDbContext.Especialidades.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Especialidades>> GetEspecialidades(int id)
        {
            var especialidad = await applicationDbContext.Especialidades.FindAsync(id);
            if (especialidad == null)
            {
                return NotFound();
            }
            return Ok(especialidad);
        }

        [HttpPost]
        public async Task<ActionResult<Especialidades>> CrearEspecialidades(Especialidades especialidades)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                applicationDbContext.Especialidades.Add(especialidades);
                await applicationDbContext.SaveChangesAsync();
                return CreatedAtAction(nameof(GetEspecialidades), new { id = especialidades.id }, especialidades);
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Ocurrió un error al crear la Especialidad Médica");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEspecialidades(int id, Especialidades especialidades)
        {
            if (id != especialidades.id)
            {
                return BadRequest("El id en la ruta no coincide con el id en el cuerpo.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await applicationDbContext.Especialidades.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            // Update allowed fields
            existing.nombre = especialidades.nombre;
            existing.descripcion = especialidades.descripcion;

            try
            {
                await applicationDbContext.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If the entity no longer exists, return 404, otherwise rethrow
                if (!await applicationDbContext.Especialidades.AnyAsync(e => e.id == id))
                {
                    return NotFound();
                }
                throw;
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Ocurrió un error al actualizar la Especialidad Médica");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEspecialidades(int id)
        {
            var especialidad = await applicationDbContext.Especialidades.FindAsync(id);
            if (especialidad == null)
            {
                return NotFound();
            }

            try
            {
                applicationDbContext.Especialidades.Remove(especialidad);
                await applicationDbContext.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Ocurrió un error al eliminar la Especialidad Médica");
            }
        }
    }
}
