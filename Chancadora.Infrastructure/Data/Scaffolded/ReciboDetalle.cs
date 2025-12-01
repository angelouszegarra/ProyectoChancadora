using System;
using System.Collections.Generic;

namespace Chancadora.Infrastructure.Data.Scaffolded;

public partial class ReciboDetalle
{
    public int Id { get; set; }

    public int IdRecibo { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal Precio { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Recibo IdReciboNavigation { get; set; } = null!;
}
