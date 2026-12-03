namespace Pedido.Application.DTOs;

public class PedidoResponseDTO
{
    public int Id { get; set; }
    public string Cliente { get; set; } = String.Empty;
    public decimal Valor { get; set; }
    public string Status { get; set; } = String.Empty;
    public DateTime DataCriacao { get; set; }
}
