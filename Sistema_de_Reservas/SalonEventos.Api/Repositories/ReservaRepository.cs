using Microsoft.EntityFrameworkCore;
using SalonEventos.Api.Context;
using SalonEventos.Api.Models;

namespace SalonEventos.Api.Repositories;

public class ReservaRepository : IReservaRepository
{
    private readonly SalonEventosContext _context;

    public ReservaRepository(SalonEventosContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Reserva>> ObtenerTodasAsync()
    {
        return await _context.Reservas.ToListAsync();
    }

    public async Task<Reserva?> ObtenerPorIdAsync(int id)
    {
        return await _context.Reservas.FindAsync(id);
    }

    public async Task<bool> ExisteSalonOcupadoEnFechaAsync(int salonId, DateTime fechaReserva, int? excluirReservaId = null)
    {
        return await _context.Reservas.AnyAsync(r =>
            (!excluirReservaId.HasValue || r.Id != excluirReservaId.Value) &&
            r.SalonId == salonId &&
            r.FechaReserva.Date == fechaReserva.Date);
    }

    public async Task<Reserva> AgregarAsync(Reserva reserva)
    {
        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();
        return reserva;
    }

    public async Task ActualizarAsync(Reserva reserva)
    {
        _context.Entry(reserva).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva is null)
        {
            return false;
        }

        _context.Reservas.Remove(reserva);
        await _context.SaveChangesAsync();
        return true;
    }
}