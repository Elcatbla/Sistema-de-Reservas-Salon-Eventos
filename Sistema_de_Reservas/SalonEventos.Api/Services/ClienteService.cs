using SalonEventos.Api.Models;
using SalonEventos.Api.Repositories;

namespace SalonEventos.Api.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<IEnumerable<Cliente>> ObtenerTodosAsync()
    {
        return await _clienteRepository.ObtenerTodosAsync();
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await _clienteRepository.ObtenerPorIdAsync(id);
    }

    public async Task<(bool Exito, string? Error, Cliente? Cliente)> CrearAsync(Cliente cliente)
    {
        var error = ValidarCliente(cliente);
        if (error is not null)
        {
            return (false, error, null);
        }

        cliente.Nombre = cliente.Nombre.Trim();
        cliente.Telefono = cliente.Telefono.Trim();
        cliente.Correo = string.IsNullOrWhiteSpace(cliente.Correo) ? null : cliente.Correo.Trim();

        var creado = await _clienteRepository.AgregarAsync(cliente);
        return (true, null, creado);
    }

    public async Task<(bool Exito, string? Error, bool NoEncontrado)> ActualizarAsync(int id, Cliente cliente)
    {
        var existente = await _clienteRepository.ObtenerPorIdAsync(id);
        if (existente is null)
        {
            return (false, null, true);
        }

        var error = ValidarCliente(cliente);
        if (error is not null)
        {
            return (false, error, false);
        }

        existente.Nombre = cliente.Nombre.Trim();
        existente.Telefono = cliente.Telefono.Trim();
        existente.Correo = string.IsNullOrWhiteSpace(cliente.Correo) ? null : cliente.Correo.Trim();

        await _clienteRepository.ActualizarAsync(existente);
        return (true, null, false);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        return await _clienteRepository.EliminarAsync(id);
    }

    private static string? ValidarCliente(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nombre))
        {
            return "El nombre del cliente es obligatorio.";
        }

        if (string.IsNullOrWhiteSpace(cliente.Telefono))
        {
            return "El teléfono del cliente es obligatorio.";
        }

        if (!string.IsNullOrWhiteSpace(cliente.Correo) && !cliente.Correo.Contains('@'))
        {
            return "El correo electrónico no tiene un formato válido.";
        }

        return null;
    }
}