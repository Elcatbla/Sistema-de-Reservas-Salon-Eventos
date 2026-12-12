using Microsoft.AspNetCore.Mvc;
using SalonEventos.Api.Models;
using SalonEventos.Api.Services;

namespace SalonEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalonesController : ControllerBase
{
    private readonly ISalonService _salonService;

    public SalonesController(ISalonService salonService)
    {
        _salonService = salonService;
    }

    // GET: api/Salones
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Salon>>> GetSalones()
    {
        var salones = await _salonService.ObtenerTodosAsync();
        return Ok(salones);
    }

    // GET: api/Salones/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Salon>> GetSalon(int id)
    {
        var salon = await _salonService.ObtenerPorIdAsync(id);
        if (salon is null)
        {
            return NotFound();
        }

        return Ok(salon);
    }

    // POST: api/Salones
    [HttpPost]
    public async Task<ActionResult<Salon>> PostSalon(Salon salon)
    {
        var resultado = await _salonService.CrearAsync(salon);
        if (!resultado.Exito || resultado.Salon is null)
        {
            return BadRequest(resultado.Error);
        }

        return CreatedAtAction(nameof(GetSalon), new { id = resultado.Salon.Id }, resultado.Salon);
    }

    // PUT: api/Salones/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSalon(int id, Salon salon)
    {
        var resultado = await _salonService.ActualizarAsync(id, salon);
        if (resultado.NoEncontrado)
        {
            return NotFound();
        }

        if (!resultado.Exito)
        {
            return BadRequest(resultado.Error);
        }

        return NoContent();
    }

    // DELETE: api/Salones/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalon(int id)
    {
        var eliminado = await _salonService.EliminarAsync(id);
        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }
}