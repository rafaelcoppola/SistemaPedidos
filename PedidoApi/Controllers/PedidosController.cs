using Microsoft.AspNetCore.Mvc;
using Pedido.Application.DTOs;
using Pedido.Application.Services;
using Pedido.Domain.Enums;

namespace PedidoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _pedidoService;

    public PedidosController(PedidoService pedidService)
    {
        _pedidoService = pedidService;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] PedidoFiltroDTO filtro)
    {
        var resultado = await _pedidoService.ListarAsync(filtro);

        return Ok(resultado);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var pedido = await _pedidoService.ObterPorIdAsync(id);

        if(pedido == null) {
            return NotFound("Pedido não encotrado!");
        }

        return Ok(pedido);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarPedidoDTO dto)
    {
        var pedidoId = await _pedidoService.CriarAsync(dto);

        return CreatedAtAction(
            nameof(Criar),
            new { id = pedidoId },
            new { id = pedidoId, mensagem = "Pedido criado com sucesso!" }
        );

    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, AtualizarPedidosDTO dto)
    {
        var atualizado = await _pedidoService.AtualizarAsync(id, dto);

        if (!atualizado) {
            return NotFound("Pedido não encontrado");
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var cancelar = await _pedidoService.CancelarAsync(id);

        if (!cancelar) {
            return NotFound("Pedido não encontrado");
        }

        return NoContent();
    }
}
