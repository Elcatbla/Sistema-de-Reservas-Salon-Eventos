using Microsoft.AspNetCore.Mvc;
using SalonEventos.Api.Models;
using SalonEventos.Api.Services;

namespace SalonEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventosController : ControllerBase
{
    private readonly IEventoService _eventoService;

    public EventosController(IEventoService eventoService)
    {
        _eventoService = eventoService;
    }

    // GET: api/Eventos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Evento>>> GetEventos()
    {
        var eventos = await _eventoService.ObtenerTodosAsync();
        return Ok(eventos);
    }

    // GET: api/Eventos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Evento>> GetEvento(int id)
    {
        var evento = await _eventoService.ObtenerPorIdAsync(id);
        if (evento is null)
        {
            return NotFound();
        }

        return Ok(evento);
    }

    // POST: api/Eventos
    [HttpPost]
    public async Task<ActionResult<Evento>> PostEvento(Evento evento)
    {
        var resultado = await _eventoService.CrearAsync(evento);
        if (!resultado.Exito || resultado.Evento is null)
        {
            return BadRequest(resultado.Error);
        }

        return CreatedAtAction(nameof(GetEvento), new { id = resultado.Evento.Id }, resultado.Evento);
    }

    // PUT: api/Eventos/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEvento(int id, Evento evento)
    {
        var resultado = await _eventoService.ActualizarAsync(id, evento);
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

    // DELETE: api/Eventos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvento(int id)
    {
        var eliminado = await _eventoService.EliminarAsync(id);
        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }
}