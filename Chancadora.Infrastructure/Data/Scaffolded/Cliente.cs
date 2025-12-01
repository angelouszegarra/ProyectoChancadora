using System;
using System.Collections.Generic;

namespace Chancadora.Infrastructure.Data.Scaffolded;

public partial class Cliente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Ruc { get; set; }

    public string? Direccion { get; set; }

    public virtual ICollection<Recibo> Recibos { get; set; } = new List<Recibo>();

    public virtual ICollection<Ventum> Venta { get; set; } = new List<Ventum>();
}
