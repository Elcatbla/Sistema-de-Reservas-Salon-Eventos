using SalonEventos.Api.Models;

namespace SalonEventos.Api.Services;

public interface IEventoService
{
    Task<IEnumerable<Evento>> ObtenerTodosAsync();
    Task<Evento?> ObtenerPorIdAsync(int id);
    Task<(bool Exito, string? Error, Evento? Evento)> CrearAsync(Evento evento);
    Task<(bool Exito, string? Error, bool NoEncontrado)> ActualizarAsync(int id, Evento evento);
    Task<bool> EliminarAsync(int id);
}