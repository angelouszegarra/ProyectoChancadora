using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;

namespace Chancadora.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Productos = new ProductoRepository(_context);
        Ventas = new VentaRepository(_context);
        Clientes = new ClienteRepository(_context);
        Usuarios = new UsuarioRepository(_context);
        Recibos = new ReciboRepository(_context);
    }

    public IProductoRepository Productos { get; private set; }
    public IVentaRepository Ventas { get; private set; }
    public IClienteRepository Clientes { get; private set; }
    public IUsuarioRepository Usuarios { get; private set; }
    public IReciboRepository Recibos { get; private set; }

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }
}