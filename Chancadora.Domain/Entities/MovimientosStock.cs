namespace Chancadora.Domain.Entities;

public class MovimientoStock
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string Tipo { get; set; } = string.Empty; // "entrada" o "salida"
    public int Cantidad { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public int? ReferenciaId { get; set; } // VentaId o ReciboId
}