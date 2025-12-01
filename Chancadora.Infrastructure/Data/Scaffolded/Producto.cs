using System;
using System.Collections.Generic;

namespace Chancadora.Infrastructure.Data.Scaffolded;

public partial class Producto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Unidad { get; set; }

    public decimal Precio { get; set; }

    public decimal? StockActual { get; set; }

    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    public virtual ICollection<MovimientoStock> MovimientoStocks { get; set; } = new List<MovimientoStock>();
}
