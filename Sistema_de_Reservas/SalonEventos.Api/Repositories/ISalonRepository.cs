using SalonEventos.Api.Models;

namespace SalonEventos.Api.Repositories;

public interface ISalonRepository
{
    Task<IEnumerable<Salon>> ObtenerTodosAsync();
    Task<Salon?> ObtenerPorIdAsync(int id);
    Task<Salon> AgregarAsync(Salon salon);
    Task<bool> ActualizarAsync(Salon salon);
    Task<bool> EliminarAsync(int id);
}