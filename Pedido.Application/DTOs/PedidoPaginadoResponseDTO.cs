namespace Pedido.Application.DTOs;

public class PedidoPaginadoResponseDTO
{
    public List<PedidoResponseDTO> Dados { get; set; }
    public int PaginaAtual { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas { get; set; }
}
