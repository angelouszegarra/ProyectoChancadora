using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Chancadora.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Usuario>> GetAll() =>
        await _context.Usuarios.ToListAsync();

    public async Task<Usuario?> GetById(int id) =>
        await _context.Usuarios.FindAsync(id);

    public async Task<Usuario> Add(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<Usuario> Update(Usuario usuario)
    {
        var existing = await _context.Usuarios.FindAsync(usuario.Id)
                       ?? throw new NotFoundException("Usuario no encontrado");

        existing.Username = usuario.Username;
        existing.Rol = usuario.Rol;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var existing = await _context.Usuarios.FindAsync(id);
        if (existing == null) return false;

        _context.Usuarios.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}