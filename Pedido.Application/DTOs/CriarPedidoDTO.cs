using System.ComponentModel.DataAnnotations;

namespace Pedido.Application.DTOs;

public class CriarPedidoDTO
{
    [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome do cliente deve ter entre 3 e 100 caracteres.")]
    public string Cliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "O valor do pedido é obrigatório.")]
    [Range(0.01, 9999999999.99, ErrorMessage = "O valor do pedido deve ser maior que zero.")]
    public decimal Valor { get; set; }
}
