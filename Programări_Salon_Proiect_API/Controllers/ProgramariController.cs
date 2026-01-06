using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Programări_Salon_Proiect_Data.Data;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgramariController : ControllerBase
    {
        private readonly SalonDbContext _context;

        public ProgramariController(SalonDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Programare>>> GetProgramari()
            => await _context.Programari
                .Include(p => p.Client)
                .Include(p => p.Service)
                .ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Programare>> GetProgramare(int id)
        {
            var programare = await _context.Programari
                .Include(p => p.Client)
                .Include(p => p.Service)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (programare == null) return NotFound();
            return programare;
        }

        [HttpPost]
        public async Task<ActionResult<Programare>> PostProgramare(Programare programare)
        {
            _context.Programari.Add(programare);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProgramare), new { id = programare.Id }, programare);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProgramare(int id, Programare programare)
        {
            if (id != programare.Id) return BadRequest();

            _context.Entry(programare).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProgramare(int id)
        {
            var programare = await _context.Programari.FindAsync(id);
            if (programare == null) return NotFound();

            _context.Programari.Remove(programare);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}