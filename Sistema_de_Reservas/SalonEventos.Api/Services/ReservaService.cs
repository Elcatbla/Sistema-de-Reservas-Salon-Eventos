using SalonEventos.Api.Context;
using SalonEventos.Api.Dtos;
using SalonEventos.Api.Models;
using SalonEventos.Api.Repositories;

namespace SalonEventos.Api.Services;

public class ReservaService : IReservaService
{
    private static readonly string[] EstadosPagoValidos = ["Pendiente", "Anticipo", "Pagado"];

    private readonly IReservaRepository _reservaRepository;
    private readonly SalonEventosContext _context;

    public ReservaService(IReservaRepository reservaRepository, SalonEventosContext context)
    {
        _reservaRepository = reservaRepository;
        _context = context;
    }

    public async Task<IEnumerable<ReservaRespuestaDto>> ObtenerTodasAsync()
    {
        var reservas = await _reservaRepository.ObtenerTodasAsync();
        return reservas.Select(MapearARespuestaDto);
    }

    public async Task<ReservaRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        var reserva = await _reservaRepository.ObtenerPorIdAsync(id);
        return reserva is null ? null : MapearARespuestaDto(reserva);
    }

    public async Task<(bool Exito, string? Error, ReservaRespuestaDto? Reserva)> CrearAsync(CrearReservaDto dto)
    {
        var validacionCampos = ValidarCamposComunes(dto);
        if (validacionCampos is not null)
        {
            return (false, validacionCampos, null);
        }

        var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
        if (cliente is null)
        {
            return (false, "El cliente especificado no existe.", null);
        }

        var salon = await _context.Salones.FindAsync(dto.SalonId);
        if (salon is null)
        {
            return (false, "El salón especificado no existe.", null);
        }

        var evento = await _context.Eventos.FindAsync(dto.EventoId);
        if (evento is null)
        {
            return (false, "El evento especificado no existe.", null);
        }

        if (evento.CantidadInvitados > salon.Capacidad)
        {
            return (false, $"La cantidad de invitados ({evento.CantidadInvitados}) supera la capacidad del salón ({salon.Capacidad}).", null);
        }

        if (dto.MontoPagado > evento.CostoEvento)
        {
            return (false, $"El monto pagado ({dto.MontoPagado:N2}) no puede superar el costo del evento ({evento.CostoEvento:N2}).", null);
        }

        bool salonOcupado = await _reservaRepository.ExisteSalonOcupadoEnFechaAsync(
            dto.SalonId,
            dto.FechaReserva);

        if (salonOcupado)
        {
            return (false, "El salón seleccionado ya está reservado para esa fecha.", null);
        }

        var nuevaReserva = new Reserva
        {
            ClienteId = dto.ClienteId,
            SalonId = dto.SalonId,
            EventoId = dto.EventoId,
            FechaReserva = dto.FechaReserva,
            MontoPagado = dto.MontoPagado,
            EstadoPago = NormalizarEstadoPago(dto.EstadoPago, dto.MontoPagado, evento.CostoEvento)
        };

        var creada = await _reservaRepository.AgregarAsync(nuevaReserva);
        return (true, null, MapearARespuestaDto(creada));
    }

    public async Task<(bool Exito, string? Error, bool NoEncontrada)> ActualizarAsync(int id, CrearReservaDto dto)
    {
        var existente = await _reservaRepository.ObtenerPorIdAsync(id);
        if (existente is null)
        {
            return (false, null, true);
        }

        var validacionCampos = ValidarCamposComunes(dto);
        if (validacionCampos is not null)
        {
            return (false, validacionCampos, false);
        }

        var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
        if (cliente is null)
        {
            return (false, "El cliente especificado no existe.", false);
        }

        var salon = await _context.Salones.FindAsync(dto.SalonId);
        if (salon is null)
        {
            return (false, "El salón especificado no existe.", false);
        }

        var evento = await _context.Eventos.FindAsync(dto.EventoId);
        if (evento is null)
        {
            return (false, "El evento especificado no existe.", false);
        }

        if (evento.CantidadInvitados > salon.Capacidad)
        {
            return (false, $"La cantidad de invitados ({evento.CantidadInvitados}) supera la capacidad del salón ({salon.Capacidad}).", false);
        }

        if (dto.MontoPagado > evento.CostoEvento)
        {
            return (false, $"El monto pagado ({dto.MontoPagado:N2}) no puede superar el costo del evento ({evento.CostoEvento:N2}).", false);
        }

        bool salonOcupado = await _reservaRepository.ExisteSalonOcupadoEnFechaAsync(
            dto.SalonId,
            dto.FechaReserva,
            excluirReservaId: id);

        if (salonOcupado)
        {
            return (false, "El salón seleccionado ya está reservado para esa fecha.", false);
        }

        existente.ClienteId = dto.ClienteId;
        existente.SalonId = dto.SalonId;
        existente.EventoId = dto.EventoId;
        existente.FechaReserva = dto.FechaReserva;
        existente.MontoPagado = dto.MontoPagado;
        existente.EstadoPago = NormalizarEstadoPago(dto.EstadoPago, dto.MontoPagado, evento.CostoEvento);

        await _reservaRepository.ActualizarAsync(existente);
        return (true, null, false);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        return await _reservaRepository.EliminarAsync(id);
    }

    private static string? ValidarCamposComunes(CrearReservaDto dto)
    {
        if (dto.ClienteId <= 0)
        {
            return "El campo ClienteId debe ser mayor que cero.";
        }

        if (dto.SalonId <= 0)
        {
            return "El campo SalonId debe ser mayor que cero.";
        }

        if (dto.EventoId <= 0)
        {
            return "El campo EventoId debe ser mayor que cero.";
        }

        if (dto.FechaReserva == default)
        {
            return "El campo FechaReserva es obligatorio.";
        }

        if (dto.MontoPagado < 0)
        {
            return "El monto pagado no puede ser negativo.";
        }

        if (!string.IsNullOrWhiteSpace(dto.EstadoPago) &&
            !EstadosPagoValidos.Contains(dto.EstadoPago.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            return "El estado de pago debe ser 'Pendiente', 'Anticipo' o 'Pagado'.";
        }

        return null;
    }

    private static string NormalizarEstadoPago(string? estadoPago, decimal montoPagado, decimal costoEvento)
    {
        if (!string.IsNullOrWhiteSpace(estadoPago))
        {
            return EstadosPagoValidos.First(e =>
                string.Equals(e, estadoPago.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (montoPagado <= 0)
        {
            return "Pendiente";
        }

        return montoPagado >= costoEvento ? "Pagado" : "Anticipo";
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