using Microsoft.EntityFrameworkCore;
using SalonEventos.Api.Models;

namespace SalonEventos.Api.Context;

public class SalonEventosContext : DbContext
{
    public SalonEventosContext(DbContextOptions<SalonEventosContext> options) : base(options)
    {
    }

    public DbSet<Salon> Salones { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Evento> Eventos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
}