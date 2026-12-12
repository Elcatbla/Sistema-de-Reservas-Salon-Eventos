using Microsoft.EntityFrameworkCore;
using SalonEventos.Api.Context;
using SalonEventos.Api.Models;

namespace SalonEventos.Api.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly SalonEventosContext _context;

    public ClienteRepository(SalonEventosContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cliente>> ObtenerTodosAsync()
    {
        return await _context.Clientes.AsNoTracking().ToListAsync();
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public async Task<Cliente> AgregarAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<bool> ActualizarAsync(Cliente cliente)
    {
        var existente = await _context.Clientes.FindAsync(cliente.Id);
        if (existente is null)
        {
            return false;
        }

        existente.Nombre = cliente.Nombre;
        existente.Telefono = cliente.Telefono;
        existente.Correo = cliente.Correo;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null)
        {
            return false;
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
        return true;
    }
}