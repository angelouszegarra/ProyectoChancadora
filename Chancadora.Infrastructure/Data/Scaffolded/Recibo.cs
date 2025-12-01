using System;
using System.Collections.Generic;

namespace Chancadora.Infrastructure.Data.Scaffolded;

public partial class Recibo
{
    public int Id { get; set; }

    public string NumeroRecibo { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public int? IdCliente { get; set; }

    public decimal Total { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual ICollection<ReciboDetalle> ReciboDetalles { get; set; } = new List<ReciboDetalle>();
}
