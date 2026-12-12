using Microsoft.EntityFrameworkCore;
using SalonEventos.Api.Context;
using SalonEventos.Api.Models;

namespace SalonEventos.Api.Repositories;

public class EventoRepository : IEventoRepository
{
    private readonly SalonEventosContext _context;

    public EventoRepository(SalonEventosContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Evento>> ObtenerTodosAsync()
    {
        return await _context.Eventos.AsNoTracking().ToListAsync();
    }

    public async Task<Evento?> ObtenerPorIdAsync(int id)
    {
        return await _context.Eventos.FindAsync(id);
    }

    public async Task<Evento> AgregarAsync(Evento evento)
    {
        _context.Eventos.Add(evento);
        await _context.SaveChangesAsync();
        return evento;
    }

    public async Task<bool> ActualizarAsync(Evento evento)
    {
        var existente = await _context.Eventos.FindAsync(evento.Id);
        if (existente is null)
        {
            return false;
        }

        existente.TipoEvento = evento.TipoEvento;
        existente.CantidadInvitados = evento.CantidadInvitados;
        existente.CostoEvento = evento.CostoEvento;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var evento = await _context.Eventos.FindAsync(id);
        if (evento is null)
        {
            return false;
        }

        _context.Eventos.Remove(evento);
        await _context.SaveChangesAsync();
        return true;
    }
}