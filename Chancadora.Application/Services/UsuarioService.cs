using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Application.DTOs;

namespace Chancadora.Application.Services;

public class UsuarioService
{
    private readonly IUnitOfWork _unitOfWork;

    public UsuarioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var usuarios = await _unitOfWork.Usuarios.GetAll();
        return usuarios.Select(u => new UsuarioDto
        {
            Id = u.Id,
            Nombre = u.Nombre,
            Rol = u.Rol
        });
    }

    public async Task<UsuarioDto?> GetByIdAsync(int id)
    {
        var usuario = await _unitOfWork.Usuarios.GetById(id);
        if (usuario == null) return null;

        return new UsuarioDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Rol = usuario.Rol
        };
    }

    public async Task<UsuarioDto> CreateAsync(UsuarioDto dto)
    {
        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Rol = dto.Rol
        };

        await _unitOfWork.Usuarios.Add(usuario);
        await _unitOfWork.CommitAsync();

        dto.Id = usuario.Id;
        return dto;
    }

    public async Task<UsuarioDto?> UpdateAsync(UsuarioDto dto)
    {
        var usuario = await _unitOfWork.Usuarios.GetById(dto.Id);
        if (usuario == null) return null;

        usuario.Nombre = dto.Nombre;
        usuario.Rol = dto.Rol;

        await _unitOfWork.Usuarios.Update(usuario);
        await _unitOfWork.CommitAsync();

        return dto;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _unitOfWork.Usuarios.Delete(id);
        await _unitOfWork.CommitAsync();
        return result;
    }
}