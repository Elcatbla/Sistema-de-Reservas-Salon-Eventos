using SalonEventos.Api.Models;

namespace SalonEventos.Api.Services;

public interface ISalonService
{
    Task<IEnumerable<Salon>> ObtenerTodosAsync();
    Task<Salon?> ObtenerPorIdAsync(int id);
    Task<(bool Exito, string? Error, Salon? Salon)> CrearAsync(Salon salon);
    Task<(bool Exito, string? Error, bool NoEncontrado)> ActualizarAsync(int id, Salon salon);
    Task<bool> EliminarAsync(int id);
}