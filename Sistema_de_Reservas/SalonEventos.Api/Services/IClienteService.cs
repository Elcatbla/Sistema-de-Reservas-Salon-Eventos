using SalonEventos.Api.Models;

namespace SalonEventos.Api.Services;

public interface IClienteService
{
    Task<IEnumerable<Cliente>> ObtenerTodosAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<(bool Exito, string? Error, Cliente? Cliente)> CrearAsync(Cliente cliente);
    Task<(bool Exito, string? Error, bool NoEncontrado)> ActualizarAsync(int id, Cliente cliente);
    Task<bool> EliminarAsync(int id);
}