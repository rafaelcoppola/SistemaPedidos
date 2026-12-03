using Pedido.Domain.Enums;

namespace Pedido.Application.DTOs;

public class PedidoFiltroDTO
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public StatusPedido? Status { get; set; }
    public string? OrdenarPor {get; set;}
    public string? Direcao { get; set; }
    public string? Cliente { get; set; }
}
