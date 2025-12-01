namespace Chancadora.Application.DTOs;

public class ReciboDto
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
}