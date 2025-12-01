using Chancadora.Domain.Entities;

namespace Chancadora.Domain.Interfaces;

public interface IReciboRepository
{
    Task<IEnumerable<Recibo>> GetAll();
    Task<Recibo?> GetById(int id);
    Task<Recibo> Add(Recibo recibo);
    Task<Recibo> Update(Recibo recibo);
    Task<bool> Delete(int id);
}