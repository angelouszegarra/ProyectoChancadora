using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Chancadora.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Producto>> GetAll() =>
        await _context.Productos.ToListAsync();

    public async Task<Producto?> GetById(int id) =>
        await _context.Productos.FindAsync(id);

    public async Task<Producto> Add(Producto producto)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return producto;
    }

    public async Task<Producto> Update(Producto producto)
    {
        var existing = await _context.Productos.FindAsync(producto.Id)
                       ?? throw new NotFoundException("Producto no encontrado");

        existing.Nombre = producto.Nombre;
        existing.Unidad = producto.Unidad;
        existing.Precio = producto.Precio;
        existing.StockActual = producto.StockActual;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var existing = await _context.Productos.FindAsync(id);
        if (existing == null) return false;

        _context.Productos.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}