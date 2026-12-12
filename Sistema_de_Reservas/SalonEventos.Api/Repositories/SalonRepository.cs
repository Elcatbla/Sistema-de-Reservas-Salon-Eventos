using Microsoft.EntityFrameworkCore;
using SalonEventos.Api.Context;
using SalonEventos.Api.Models;

namespace SalonEventos.Api.Repositories;

public class SalonRepository : ISalonRepository
{
    private readonly SalonEventosContext _context;

    public SalonRepository(SalonEventosContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Salon>> ObtenerTodosAsync()
    {
        return await _context.Salones.AsNoTracking().ToListAsync();
    }

    public async Task<Salon?> ObtenerPorIdAsync(int id)
    {
        return await _context.Salones.FindAsync(id);
    }

    public async Task<Salon> AgregarAsync(Salon salon)
    {
        _context.Salones.Add(salon);
        await _context.SaveChangesAsync();
        return salon;
    }

    public async Task<bool> ActualizarAsync(Salon salon)
    {
        var existente = await _context.Salones.FindAsync(salon.Id);
        if (existente is null)
        {
            return false;
        }

        existente.Nombre = salon.Nombre;
        existente.Capacidad = salon.Capacidad;
        existente.PrecioBase = salon.PrecioBase;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var salon = await _context.Salones.FindAsync(id);
        if (salon is null)
        {
            return false;
        }

        _context.Salones.Remove(salon);
        await _context.SaveChangesAsync();
        return true;
    }
}