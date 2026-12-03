using PedidoEntity = Pedido.Domain.Entites.Pedido;
using Pedido.Domain.Enums;
using Pedido.Application.DTOs;

namespace Pedido.Application.Interface;

public interface IPedidoRepository
{
    Task AdicionarAsync(PedidoEntity pedido);

    Task<PedidoEntity?> ObterPorIdAsync(int id);

    Task<List<PedidoEntity>> ListarAsync(PedidoFiltroDTO filtro);

    Task AtualizarAsync(PedidoEntity pedido);

    Task<int> ContarAsync(PedidoFiltroDTO filtro);
}
