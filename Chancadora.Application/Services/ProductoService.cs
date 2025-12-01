using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Application.DTOs;
using Chancadora.Domain.Entities;

namespace Chancadora.Application.Services;

public class ProductoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductoDto>> GetAllAsync()
    {
        var productos = await _unitOfWork.Productos.GetAll();
        return productos.Select(p => new ProductoDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Unidad = p.Unidad,
            Precio = p.Precio,
            StockActual = p.StockActual
        });
    }

    public async Task<ProductoDto?> GetByIdAsync(int id)
    {
        var producto = await _unitOfWork.Productos.GetById(id);
        if (producto == null) return null;

        return new ProductoDto
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Unidad = producto.Unidad,
            Precio = producto.Precio,
            StockActual = producto.StockActual
        };
    }

    public async Task<ProductoDto> CreateAsync(ProductoDto dto)
    {
        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Unidad = dto.Unidad,
            Precio = dto.Precio,
            StockActual = dto.StockActual
        };

        await _unitOfWork.Productos.Add(producto);
        await _unitOfWork.CommitAsync();

        dto.Id = producto.Id;
        return dto;
    }

    public async Task<ProductoDto?> UpdateAsync(ProductoDto dto)
    {
        var producto = await _unitOfWork.Productos.GetById(dto.Id);
        if (producto == null) return null;

        producto.Nombre = dto.Nombre;
        producto.Unidad = dto.Unidad;
        producto.Precio = dto.Precio;
        producto.StockActual = dto.StockActual;

        await _unitOfWork.Productos.Update(producto);
        await _unitOfWork.CommitAsync();

        return dto;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _unitOfWork.Productos.Delete(id);
        await _unitOfWork.CommitAsync();
        return result;
    }
}
