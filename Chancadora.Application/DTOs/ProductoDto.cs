namespace Chancadora.Application.DTOs;

public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Unidad { get; set; }
    public decimal Precio { get; set; }
    public decimal? StockActual { get; set; }
}