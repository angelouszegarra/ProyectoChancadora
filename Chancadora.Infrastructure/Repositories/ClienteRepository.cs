using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Chancadora.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cliente>> GetAll() =>
        await _context.Clientes.ToListAsync();

    public async Task<Cliente?> GetById(int id) =>
        await _context.Clientes.FindAsync(id);

    public async Task<Cliente> Add(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<Cliente> Update(Cliente cliente)
    {
        var existing = await _context.Clientes.FindAsync(cliente.Id)
                       ?? throw new NotFoundException("Cliente no encontrado");

        existing.Nombre = cliente.Nombre;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var existing = await _context.Clientes.FindAsync(id);
        if (existing == null) return false;

        _context.Clientes.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}