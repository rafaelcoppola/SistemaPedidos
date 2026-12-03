using Microsoft.EntityFrameworkCore;
using Pedido.Application.Interface;
using Pedido.Application.DTOs;
using Pedido.Infrastructure.Data;
using PedidoEntity = Pedido.Domain.Entites.Pedido;
using Pedido.Domain.Enums;

namespace Pedido.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;

    public PedidoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(PedidoEntity pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<PedidoEntity?> ObterPorIdAsync(int id)
    {
        return await _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<PedidoEntity>> ListarAsync(PedidoFiltroDTO filtro)
    {
        var query = _context.Pedidos.AsQueryable();

        if (filtro.Status.HasValue) {
            query = query.Where(p => p.Status == filtro.Status.Value);
        }

        if (!string.IsNullOrEmpty(filtro.Cliente)) {
            query = query.Where(p => p.Cliente.Contains(filtro.Cliente));
        }

        query = filtro.OrdenarPor?.ToLower() switch {
            "valor" => filtro.Direcao?.ToLower() == "desc" ? query.OrderByDescending(p => p.Valor) : query.OrderBy(p => p.Valor),
            "cliente" => filtro.Direcao?.ToLower() == "desc" ? query.OrderByDescending(p => p.Cliente) : query.OrderBy(p => p.Cliente),
            "data" => filtro.Direcao?.ToLower() == "desc" ? query.OrderByDescending(p => p.DataCriacao) : query.OrderBy(p => p.DataCriacao),
            _ => query.OrderBy(p => p.Id)
        };

        return await query
            .Skip((filtro.Page - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .ToListAsync();
    }

    public async Task AtualizarAsync(PedidoEntity pedido)
    {
        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<int> ContarAsync(PedidoFiltroDTO filtro)
    {
        var query = _context.Pedidos.AsQueryable();

        if (filtro.Status.HasValue) {
            query = query.Where(p => p.Status == filtro.Status.Value);
        }

        if (!string.IsNullOrEmpty(filtro.Cliente)) {
            query = query.Where(p => p.Cliente.Contains(filtro.Cliente));
        }

        return await query.CountAsync();
    }
}
