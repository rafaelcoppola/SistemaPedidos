using System.ComponentModel.DataAnnotations;

namespace Pedido.Application.DTOs;

public class AtualizarPedidosDTO
{
    [Range(0.01, 9999999999.99, ErrorMessage = "O valor do pedido deve ser maior que zero.")]
    public decimal Valor { get; set; }
}
