using Microsoft.AspNetCore.Mvc;
using SalonEventos.Api.Models;
using SalonEventos.Api.Services;

namespace SalonEventos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    // GET: api/Clientes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
    {
        var clientes = await _clienteService.ObtenerTodosAsync();
        return Ok(clientes);
    }

    // GET: api/Clientes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Cliente>> GetCliente(int id)
    {
        var cliente = await _clienteService.ObtenerPorIdAsync(id);
        if (cliente is null)
        {
            return NotFound();
        }

        return Ok(cliente);
    }

    // POST: api/Clientes
    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
    {
        var resultado = await _clienteService.CrearAsync(cliente);
        if (!resultado.Exito || resultado.Cliente is null)
        {
            return BadRequest(resultado.Error);
        }

        return CreatedAtAction(nameof(GetCliente), new { id = resultado.Cliente.Id }, resultado.Cliente);
    }

    // PUT: api/Clientes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCliente(int id, Cliente cliente)
    {
        var resultado = await _clienteService.ActualizarAsync(id, cliente);
        if (resultado.NoEncontrado)
        {
            return NotFound();
        }

        if (!resultado.Exito)
        {
            return BadRequest(resultado.Error);
        }

        return NoContent();
    }

    // DELETE: api/Clientes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCliente(int id)
    {
        var eliminado = await _clienteService.EliminarAsync(id);
        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }
}