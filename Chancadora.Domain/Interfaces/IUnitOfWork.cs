namespace Chancadora.Domain.Interfaces;

public interface IUnitOfWork
{
    IProductoRepository Productos { get; }
    IVentaRepository Ventas { get; }
    IClienteRepository Clientes { get; }
    IUsuarioRepository Usuarios { get; }
    IReciboRepository Recibos { get; }

    Task<int> CommitAsync();
}