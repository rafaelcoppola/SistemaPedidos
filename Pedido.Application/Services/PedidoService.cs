using Pedido.Application.DTOs;
using Pedido.Application.Interface;
using Pedido.Domain.Enums;
using PedidoEntity = Pedido.Domain.Entites.Pedido;

namespace Pedido.Application.Services;

public class PedidoService
{
    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }
    public async Task<PedidoPaginadoResponseDTO> ListarAsync(PedidoFiltroDTO filtro)
    {
        if (filtro.Page < 1) {
            throw new ArgumentException("A página deve ser maior que zero.");
        }

        if (filtro.PageSize < 1 || filtro.PageSize > 100) {
            throw new ArgumentException("O tamanho da página deve ser entre 1 e 100");
        }

        var pedidos = await _pedidoRepository.ListarAsync(filtro);
        var totalRegistros = await _pedidoRepository.ContarAsync(filtro);
        var totalPaginas = (int)Math.Ceiling((double)totalRegistros / filtro.PageSize);

        return new PedidoPaginadoResponseDTO {
            Dados = pedidos.Select(p => new PedidoResponseDTO {
                Id = p.Id,
                Cliente = p.Cliente,
                Valor = p.Valor,
                Status = p.Status.ToString(),
                DataCriacao = p.DataCriacao
            }).ToList(),
            PaginaAtual = filtro.Page,
            TamanhoPagina = filtro.PageSize,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas 
        };
    }

    public async Task<PedidoResponseDTO> ObterPorIdAsync(int id)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(id);

        if(pedido == null) {
            return null;
        }

        return new PedidoResponseDTO {
            Id = pedido.Id,
            Cliente = pedido.Cliente,
            Valor = pedido.Valor,
            Status = pedido.Status.ToString(),
            DataCriacao = pedido.DataCriacao
        };
    }

    public async Task<int> CriarAsync(CriarPedidoDTO dto)
    {
        var pedido = new PedidoEntity(dto.Cliente, dto.Valor);

        await _pedidoRepository.AdicionarAsync(pedido);

        return pedido.Id;
    }

    public async Task<bool> AtualizarAsync(int id, AtualizarPedidosDTO dto)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(id);

        if(pedido == null) {
            return false;
        }

        pedido.AtualizarValor(dto.Valor);

        await _pedidoRepository.AtualizarAsync(pedido);

        return true;
    }

    public async Task<bool> CancelarAsync(int id)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(id);

        if (pedido == null) {
            return false;
        }

        pedido.Cancelar();

        await _pedidoRepository.AtualizarAsync(pedido);

        return true;
    }
}
