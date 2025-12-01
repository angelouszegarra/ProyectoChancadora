using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Chancadora.Infrastructure.Repositories;

public class ReciboRepository : IReciboRepository
{
    private readonly AppDbContext _context;

    public ReciboRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Recibo>> GetAll() =>
        await _context.Recibos.Include(r => r.Venta).ToListAsync();

    public async Task<Recibo?> GetById(int id) =>
        await _context.Recibos.Include(r => r.Venta)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Recibo> Add(Recibo recibo)
    {
        _context.Recibos.Add(recibo);
        await _context.SaveChangesAsync();
        return recibo;
    }

    public async Task<Recibo> Update(Recibo recibo)
    {
        var existing = await _context.Recibos.FindAsync(recibo.Id)
                       ?? throw new NotFoundException("Recibo no encontrado");

        existing.Fecha = recibo.Fecha;
        existing.Total = recibo.Total;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var existing = await _context.Recibos.FindAsync(id);
        if (existing == null) return false;

        _context.Recibos.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}