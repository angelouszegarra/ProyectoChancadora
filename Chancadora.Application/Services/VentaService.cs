using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Application.DTOs;

namespace Chancadora.Application.Services;

public class VentaService
{
    private readonly IUnitOfWork _unitOfWork;

    public VentaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<VentaDto>> GetAllAsync()
    {
        var ventas = await _unitOfWork.Ventas.GetAll();
        return ventas.Select(v => new VentaDto
        {
            Id = v.Id,
            Fecha = v.Fecha,
            Detalles = v.DetalleVenta.Select(d => new DetalleVentaDto
            {
                Id = d.Id,
                ProductoId = d.IdProducto,
                Cantidad = d.Cantidad,
                Precio = d.Precio
            }).ToList()
        });
    }

    public async Task<VentaDto?> GetByIdAsync(int id)
    {
        var venta = await _unitOfWork.Ventas.GetById(id);
        if (venta == null) return null;

        return new VentaDto
        {
            Id = venta.Id,
            Fecha = venta.Fecha,
            Detalles = venta.DetalleVenta.Select(d => new DetalleVentaDto
            {
                Id = d.Id,
                ProductoId = d.IdProducto,
                Cantidad = d.Cantidad,
                Precio = d.Precio
            }).ToList()
        };
    }

    public async Task<VentaDto> CreateAsync(VentaDto dto)
    {
        var venta = new Ventum
        {
            Fecha = dto.Fecha,
            DetalleVenta = dto.Detalles.Select(d => new DetalleVentum
            {
                IdProducto = d.ProductoId,
                Cantidad = d.Cantidad,
                Precio = d.Precio
            }).ToList()
        };

        await _unitOfWork.Ventas.Add(venta);
        await _unitOfWork.CommitAsync();

        dto.Id = venta.Id;
        return dto;
    }
}