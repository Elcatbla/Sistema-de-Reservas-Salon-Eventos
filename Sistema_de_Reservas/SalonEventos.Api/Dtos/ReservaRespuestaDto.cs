namespace SalonEventos.Api.Dtos;

public class ReservaRespuestaDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int SalonId { get; set; }
    public int EventoId { get; set; }
    public DateTime FechaReserva { get; set; }
    public decimal MontoPagado { get; set; }
    public string EstadoPago { get; set; } = string.Empty;
}