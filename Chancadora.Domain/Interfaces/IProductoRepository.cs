using Chancadora.Domain.Entities;

namespace Chancadora.Domain.Interfaces;

public interface IProductoRepository
{
    Task<IEnumerable<Producto>> GetAll();
    Task<Producto?> GetById(int id);
    Task<Producto> Add(Producto producto);
    Task<Producto> Update(Producto producto);
    Task<bool> Delete(int id);
    Task CambiarPrecio(int id, decimal nuevoPrecio, int idUsuario);
}