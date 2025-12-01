using System;
using System.Collections.Generic;

namespace Chancadora.Domain.Entities;

public class Venta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public List<DetalleVenta> Detalles { get; set; } = new();
}