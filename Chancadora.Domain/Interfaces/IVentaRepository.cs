using Chancadora.Domain.Entities;

namespace Chancadora.Domain.Interfaces;

public interface IVentaRepository
{
    Task<IEnumerable<Venta>> GetAll();
    Task<Venta?> GetById(int id);
    Task<Venta> Add(Venta venta);
    Task<Venta> Update(Venta venta);
    Task<bool> Delete(int id);
}