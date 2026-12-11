namespace SalonEventos.Api.Models;

public class Salon
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public decimal PrecioBase { get; set; }
}