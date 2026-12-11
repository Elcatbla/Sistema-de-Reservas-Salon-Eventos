using SalonEventos.Api.Models;

namespace SalonEventos.Api.Repositories;

public interface IReservaRepository
{
    Task<IEnumerable<Reserva>> ObtenerTodasAsync();
    Task<Reserva?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteSalonOcupadoEnFechaAsync(int salonId, DateTime fechaReserva, int? excluirReservaId = null);
    Task<Reserva> AgregarAsync(Reserva reserva);
    Task ActualizarAsync(Reserva reserva);
    Task<bool> EliminarAsync(int id);
}