using Chancadora.Domain.Interfaces;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Application.DTOs;

namespace Chancadora.Application.Services;

public class ReciboService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReciboService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ReciboDto>> GetAllAsync()
    {
        var recibos = await _unitOfWork.Recibos.GetAll();
        return recibos.Select(r => new ReciboDto
        {
            Id = r.Id,
            VentaId = r.IdVenta,
            Fecha = r.Fecha,
            Total = r.Total
        });
    }

    public async Task<ReciboDto?> GetByIdAsync(int id)
    {
        var recibo = await _unitOfWork.Recibos.GetById(id);
        if (recibo == null) return null;

        return new ReciboDto
        {
            Id = recibo.Id,
            VentaId = recibo.IdVenta,
            Fecha = recibo.Fecha,
            Total = recibo.Total
        };
    }

    public async Task<ReciboDto> CreateAsync(ReciboDto dto)
    {
        var recibo = new Recibo
        {
            IdVenta = dto.VentaId,
            Fecha = dto.Fecha,
            Total = dto.Total
        };

        await _unitOfWork.Recibos.Add(recibo);
        await _unitOfWork.CommitAsync();

        dto.Id = recibo.Id;
        return dto;
    }
}