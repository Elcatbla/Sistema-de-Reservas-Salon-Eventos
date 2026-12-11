using Microsoft.AspNetCore.Mvc;
using SalonEventos.Api.Context;
using SalonEventos.Api.Dtos;
using SalonEventos.Api.Models;
using SalonEventos.Api.Repositories;

namespace SalonEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly IReservaRepository _reservaRepository;
    private readonly SalonEventosContext _context;

    public ReservasController(IReservaRepository reservaRepository, SalonEventosContext context)
    {
        _reservaRepository = reservaRepository;
        _context = context;
    }

    // GET: api/Reservas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaRespuestaDto>>> GetReservas()
    {
        var reservas = await _reservaRepository.ObtenerTodasAsync();
        var respuesta = reservas.Select(MapearARespuestaDto);
        return Ok(respuesta);
    }

    // GET: api/Reservas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReservaRespuestaDto>> GetReserva(int id)
    {
        var reserva = await _reservaRepository.ObtenerPorIdAsync(id);
        if (reserva is null)
        {
            return NotFound();
        }

        return Ok(MapearARespuestaDto(reserva));
    }

    // POST: api/Reservas
    [HttpPost]
    public async Task<ActionResult<ReservaRespuestaDto>> PostReserva(CrearReservaDto dto)
    {
        var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
        if (cliente is null)
        {
            return BadRequest("El cliente especificado no existe.");
        }

        var salon = await _context.Salones.FindAsync(dto.SalonId);
        if (salon is null)
        {
            return BadRequest("El salón especificado no existe.");
        }

        var evento = await _context.Eventos.FindAsync(dto.EventoId);
        if (evento is null)
        {
            return BadRequest("El evento especificado no existe.");
        }

        if (evento.CantidadInvitados > salon.Capacidad)
        {
            return BadRequest($"La cantidad de invitados ({evento.CantidadInvitados}) supera la capacidad del salón ({salon.Capacidad}).");
        }

        if (dto.MontoPagado < 0)
        {
            return BadRequest("El monto pagado no puede ser negativo.");
        }

        if (dto.MontoPagado > evento.CostoEvento)
        {
            return BadRequest($"El monto pagado ({dto.MontoPagado:N2}) no puede superar el costo del evento ({evento.CostoEvento:N2}).");
        }

        bool salonOcupado = await _reservaRepository.ExisteSalonOcupadoEnFechaAsync(
            dto.SalonId,
            dto.FechaReserva);

        if (salonOcupado)
        {
            return BadRequest("El salón seleccionado ya está reservado para esa fecha.");
        }

        var nuevaReserva = new Reserva
        {
            ClienteId = dto.ClienteId,
            SalonId = dto.SalonId,
            EventoId = dto.EventoId,
            FechaReserva = dto.FechaReserva,
            MontoPagado = dto.MontoPagado,
            EstadoPago = string.IsNullOrWhiteSpace(dto.EstadoPago) ? "Pendiente" : dto.EstadoPago
        };

        var creada = await _reservaRepository.AgregarAsync(nuevaReserva);
        var respuestaDto = MapearARespuestaDto(creada);

        return CreatedAtAction(nameof(GetReserva), new { id = respuestaDto.Id }, respuestaDto);
    }

    // PUT: api/Reservas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReserva(int id, CrearReservaDto dto)
    {
        var existente = await _reservaRepository.ObtenerPorIdAsync(id);
        if (existente is null)
        {
            return NotFound();
        }

        if (dto.MontoPagado < 0)
        {
            return BadRequest("El monto pagado no puede ser negativo.");
        }

        bool salonOcupado = await _reservaRepository.ExisteSalonOcupadoEnFechaAsync(
            dto.SalonId,
            dto.FechaReserva,
            excluirReservaId: id);

        if (salonOcupado)
        {
            return BadRequest("El salón seleccionado ya está reservado para esa fecha.");
        }

        existente.ClienteId = dto.ClienteId;
        existente.SalonId = dto.SalonId;
        existente.EventoId = dto.EventoId;
        existente.FechaReserva = dto.FechaReserva;
        existente.MontoPagado = dto.MontoPagado;
        existente.EstadoPago = string.IsNullOrWhiteSpace(dto.EstadoPago) ? existente.EstadoPago : dto.EstadoPago;

        await _reservaRepository.ActualizarAsync(existente);
        return NoContent();
    }

    // DELETE: api/Reservas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReserva(int id)
    {
        var eliminado = await _reservaRepository.EliminarAsync(id);
        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }

    private static ReservaRespuestaDto MapearARespuestaDto(Reserva reserva) => new()
    {
        Id = reserva.Id,
        ClienteId = reserva.ClienteId,
        SalonId = reserva.SalonId,
        EventoId = reserva.EventoId,
        FechaReserva = reserva.FechaReserva,
        MontoPagado = reserva.MontoPagado,
        EstadoPago = reserva.EstadoPago
    };
}