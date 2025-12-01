using System;
using System.Collections.Generic;

namespace Chancadora.Infrastructure.Data.Scaffolded;

public partial class MovimientoStock
{
    public int Id { get; set; }

    public int IdProducto { get; set; }

    public string Tipo { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Motivo { get; set; }

    public int? ReferenciaId { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
