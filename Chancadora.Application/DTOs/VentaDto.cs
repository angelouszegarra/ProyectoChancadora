namespace Chancadora.Application.DTOs;

public class VentaDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public List<DetalleVentaDto> Detalles { get; set; } = new();
}