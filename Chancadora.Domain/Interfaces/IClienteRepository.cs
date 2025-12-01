using Chancadora.Domain.Entities;

namespace Chancadora.Domain.Interfaces;

public interface IClienteRepository
{
    Task GetAll();
    Task GetById(int id);
    Task<Cliente> Add(Cliente cliente);
    Task<Cliente> Update(Cliente cliente);
    Task<bool> Delete(int id);
}