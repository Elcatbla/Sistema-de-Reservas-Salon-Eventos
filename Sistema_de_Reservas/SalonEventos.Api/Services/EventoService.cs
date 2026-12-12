using SalonEventos.Api.Models;
using SalonEventos.Api.Repositories;

namespace SalonEventos.Api.Services;

public class EventoService : IEventoService
{
    private readonly IEventoRepository _eventoRepository;

    public EventoService(IEventoRepository eventoRepository)
    {
        _eventoRepository = eventoRepository;
    }

    public async Task<IEnumerable<Evento>> ObtenerTodosAsync()
    {
        return await _eventoRepository.ObtenerTodosAsync();
    }

    public async Task<Evento?> ObtenerPorIdAsync(int id)
    {
        return await _eventoRepository.ObtenerPorIdAsync(id);
    }

    public async Task<(bool Exito, string? Error, Evento? Evento)> CrearAsync(Evento evento)
    {
        var error = ValidarEvento(evento);
        if (error is not null)
        {
            return (false, error, null);
        }

        evento.TipoEvento = evento.TipoEvento.Trim();
        var creado = await _eventoRepository.AgregarAsync(evento);
        return (true, null, creado);
    }

    public async Task<(bool Exito, string? Error, bool NoEncontrado)> ActualizarAsync(int id, Evento evento)
    {
        var existente = await _eventoRepository.ObtenerPorIdAsync(id);
        if (existente is null)
        {
            return (false, null, true);
        }

        var error = ValidarEvento(evento);
        if (error is not null)
        {
            return (false, error, false);
        }

        existente.TipoEvento = evento.TipoEvento.Trim();
        existente.CantidadInvitados = evento.CantidadInvitados;
        existente.CostoEvento = evento.CostoEvento;

        await _eventoRepository.ActualizarAsync(existente);
        return (true, null, false);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        return await _eventoRepository.EliminarAsync(id);
    }

    private static string? ValidarEvento(Evento evento)
    {
        if (string.IsNullOrWhiteSpace(evento.TipoEvento))
        {
            return "El tipo de evento es obligatorio.";
        }

        if (evento.CantidadInvitados <= 0)
        {
            return "La cantidad de invitados debe ser mayor que cero.";
        }

        if (evento.CostoEvento < 0)
        {
            return "El costo del evento no puede ser negativo.";
        }

        return null;
    }
}