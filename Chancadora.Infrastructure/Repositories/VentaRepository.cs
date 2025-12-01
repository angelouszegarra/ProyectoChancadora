using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Chancadora.Infrastructure.Repositories;

public class VentaRepository : IVentaRepository
{
    private readonly AppDbContext _context;

    public VentaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Ventum>> GetAll() =>
        await _context.Venta.Include(v => v.DetalleVenta).ToListAsync();

    public async Task<Ventum?> GetById(int id) =>
        await _context.Venta.Include(v => v.DetalleVenta)
            .FirstOrDefaultAsync(v => v.Id == id);

    public async Task<Ventum> Add(Ventum venta)
    {
        _context.Venta.Add(venta);
        await _context.SaveChangesAsync();
        return venta;
    }

    public async Task<Ventum> Update(Ventum venta)
    {
        var existing = await _context.Venta.FindAsync(venta.Id)
                       ?? throw new NotFoundException("Venta no encontrada");

        existing.Fecha = venta.Fecha;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var existing = await _context.Venta.FindAsync(id);
        if (existing == null) return false;

        _context.Venta.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}