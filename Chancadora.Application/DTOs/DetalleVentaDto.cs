namespace Chancadora.Application.DTOs;

public class DetalleVentaDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal Precio { get; set; }
}