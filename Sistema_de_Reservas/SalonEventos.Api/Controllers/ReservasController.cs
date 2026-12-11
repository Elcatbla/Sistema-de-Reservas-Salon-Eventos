using Microsoft.AspNetCore.Mvc;
using SalonEventos.Api.Dtos;
using SalonEventos.Api.Services;

namespace SalonEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly IReservaService _reservaService;

    public ReservasController(IReservaService reservaService)
    {
        _reservaService = reservaService;
    }

    // GET: api/Reservas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaRespuestaDto>>> GetReservas()
    {
        var reservas = await _reservaService.ObtenerTodasAsync();
        return Ok(reservas);
    }

    // GET: api/Reservas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReservaRespuestaDto>> GetReserva(int id)
    {
        var reserva = await _reservaService.ObtenerPorIdAsync(id);
        if (reserva is null)
        {
            return NotFound();
        }

        return Ok(reserva);
    }

    // POST: api/Reservas
    [HttpPost]
    public async Task<ActionResult<ReservaRespuestaDto>> PostReserva(CrearReservaDto dto)
    {
        var resultado = await _reservaService.CrearAsync(dto);
        if (!resultado.Exito || resultado.Reserva is null)
        {
            return BadRequest(resultado.Error);
        }

        return CreatedAtAction(nameof(GetReserva), new { id = resultado.Reserva.Id }, resultado.Reserva);
    }

    // PUT: api/Reservas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReserva(int id, CrearReservaDto dto)
    {
        var resultado = await _reservaService.ActualizarAsync(id, dto);
        if (resultado.NoEncontrada)
        {
            return NotFound();
        }

        if (!resultado.Exito)
        {
            return BadRequest(resultado.Error);
        }

        return NoContent();
    }

    // DELETE: api/Reservas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReserva(int id)
    {
        var eliminado = await _reservaService.EliminarAsync(id);
        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }
}