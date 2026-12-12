using SalonEventos.Api.Models;
using SalonEventos.Api.Repositories;

namespace SalonEventos.Api.Services;

public class SalonService : ISalonService
{
    private readonly ISalonRepository _salonRepository;

    public SalonService(ISalonRepository salonRepository)
    {
        _salonRepository = salonRepository;
    }

    public async Task<IEnumerable<Salon>> ObtenerTodosAsync()
    {
        return await _salonRepository.ObtenerTodosAsync();
    }

    public async Task<Salon?> ObtenerPorIdAsync(int id)
    {
        return await _salonRepository.ObtenerPorIdAsync(id);
    }

    public async Task<(bool Exito, string? Error, Salon? Salon)> CrearAsync(Salon salon)
    {
        var error = ValidarSalon(salon);
        if (error is not null)
        {
            return (false, error, null);
        }

        salon.Nombre = salon.Nombre.Trim();
        var creado = await _salonRepository.AgregarAsync(salon);
        return (true, null, creado);
    }

    public async Task<(bool Exito, string? Error, bool NoEncontrado)> ActualizarAsync(int id, Salon salon)
    {
        var existente = await _salonRepository.ObtenerPorIdAsync(id);
        if (existente is null)
        {
            return (false, null, true);
        }

        var error = ValidarSalon(salon);
        if (error is not null)
        {
            return (false, error, false);
        }

        existente.Nombre = salon.Nombre.Trim();
        existente.Capacidad = salon.Capacidad;
        existente.PrecioBase = salon.PrecioBase;

        await _salonRepository.ActualizarAsync(existente);
        return (true, null, false);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        return await _salonRepository.EliminarAsync(id);
    }

    private static string? ValidarSalon(Salon salon)
    {
        if (string.IsNullOrWhiteSpace(salon.Nombre))
        {
            return "El nombre del salón es obligatorio.";
        }

        if (salon.Capacidad <= 0)
        {
            return "La capacidad del salón debe ser mayor que cero.";
        }

        if (salon.PrecioBase < 0)
        {
            return "El precio base no puede ser negativo.";
        }

        return null;
    }
}