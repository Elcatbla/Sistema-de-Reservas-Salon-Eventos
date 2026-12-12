using SalonEventos.Api.Models;

namespace SalonEventos.Api.Repositories;

public interface IEventoRepository
{
    Task<IEnumerable<Evento>> ObtenerTodosAsync();
    Task<Evento?> ObtenerPorIdAsync(int id);
    Task<Evento> AgregarAsync(Evento evento);
    Task<bool> ActualizarAsync(Evento evento);
    Task<bool> EliminarAsync(int id);
}