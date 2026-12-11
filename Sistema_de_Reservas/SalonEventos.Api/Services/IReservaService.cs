using SalonEventos.Api.Dtos;

namespace SalonEventos.Api.Services;

public interface IReservaService
{
    Task<IEnumerable<ReservaRespuestaDto>> ObtenerTodasAsync();
    Task<ReservaRespuestaDto?> ObtenerPorIdAsync(int id);
    Task<(bool Exito, string? Error, ReservaRespuestaDto? Reserva)> CrearAsync(CrearReservaDto dto);
    Task<(bool Exito, string? Error, bool NoEncontrada)> ActualizarAsync(int id, CrearReservaDto dto);
    Task<bool> EliminarAsync(int id);
}