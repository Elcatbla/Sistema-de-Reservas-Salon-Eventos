namespace SalonEventos.Api.Models;

public class Evento
{
    public int Id { get; set; }
    public string TipoEvento { get; set; } = string.Empty;
    public int CantidadInvitados { get; set; }
    public decimal CostoEvento { get; set; }
}