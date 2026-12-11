using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonEventos.Api.Context;
using SalonEventos.Api.Models;

namespace SalonEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalonesController : ControllerBase
{
    private readonly SalonEventosContext _context;

    public SalonesController(SalonEventosContext context)
    {
        _context = context;
    }

    // GET: api/Salones
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Salon>>> GetSalones()
    {
        return await _context.Salones.ToListAsync();
    }

    // GET: api/Salones/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Salon>> GetSalon(int id)
    {
        var salon = await _context.Salones.FindAsync(id);
        if (salon is null)
        {
            return NotFound();
        }
        return salon;
    }

    // POST: api/Salones
    [HttpPost]
    public async Task<ActionResult<Salon>> PostSalon(Salon salon)
    {
        _context.Salones.Add(salon);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSalon), new { id = salon.Id }, salon);
    }

    // PUT: api/Salones/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSalon(int id, Salon salon)
    {
        if (id != salon.Id)
        {
            return BadRequest("El ID de la ruta no coincide con el ID del salón.");
        }

        _context.Entry(salon).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.Salones.AnyAsync(s => s.Id == id);
            if (!existe)
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/Salones/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalon(int id)
    {
        var salon = await _context.Salones.FindAsync(id);
        if (salon is null)
        {
            return NotFound();
        }

        _context.Salones.Remove(salon);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}