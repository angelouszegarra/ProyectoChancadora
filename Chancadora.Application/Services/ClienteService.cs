using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Application.DTOs;

namespace Chancadora.Application.Services;

public class ClienteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ClienteDto>> GetAllAsync()
    {
        var clientes = await _unitOfWork.Clientes.GetAll();
        return clientes.Select(c => new ClienteDto
        {
            Id = c.Id,
            Nombre = c.Nombre
        });
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var cliente = await _unitOfWork.Clientes.GetById(id);
        if (cliente == null) return null;

        return new ClienteDto
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre
        };
    }

    public async Task<ClienteDto> CreateAsync(ClienteDto dto)
    {
        var cliente = new Cliente
        {
            Nombre = dto.Nombre
        };

        await _unitOfWork.Clientes.Add(cliente);
        await _unitOfWork.CommitAsync();

        dto.Id = cliente.Id;
        return dto;
    }

    public async Task<ClienteDto?> UpdateAsync(ClienteDto dto)
    {
        var cliente = await _unitOfWork.Clientes.GetById(dto.Id);
        if (cliente == null) return null;

        cliente.Nombre = dto.Nombre;
        await _unitOfWork.Clientes.Update(cliente);
        await _unitOfWork.CommitAsync();

        return dto;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _unitOfWork.Clientes.Delete(id);
        await _unitOfWork.CommitAsync();
        return result;
    }
}