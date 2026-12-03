using Pedido.Domain.Enums;

namespace Pedido.Domain.Entites;

public class Pedido
{
    public int Id { get; private set; }
    public string Cliente { get; private set; } = String.Empty;
    public decimal Valor { get; private set; }
    public StatusPedido Status { get; private set; }
    public DateTime DataCriacao { get; private set; }

    public Pedido(string cliente, decimal valor)
    {
        if (string.IsNullOrWhiteSpace(cliente)) {
            throw new ArgumentException("O nome do cliente não pode ser vazio.", nameof(cliente));
        }

        if (valor <= 0) {
            throw new ArgumentException("O valor do pedido deve ser positivo.", nameof(valor));
        }

        Cliente = cliente;
        Valor = valor;
        Status = StatusPedido.Pendente;
        DataCriacao = DateTime.Now;
    }

    public void Aprovar()
    {
        if (Status != StatusPedido.Pendente) {
            throw new InvalidOperationException("Somente pedidos pendentes podem ser aprovados");
        }

        Status = StatusPedido.Aprovado;
    }

    public void Cancelar()
    {
        if(Status == StatusPedido.Cancelado) {
            throw new InvalidOperationException("O pedido já está cancelado.");
        }

        Status = StatusPedido.Cancelado;
    }

    public void AtualizarValor(decimal novoValor)
    {
        if(Status == StatusPedido.Cancelado) {
            throw new InvalidOperationException("Não é possível atualizar o valor de um pedido cancelado.");
        }

        if(novoValor <= 0) {
            throw new ArgumentException("Valor Inválido. O valor do pedido deve ser maior que zero.", nameof(novoValor));
        }

        Valor = novoValor;
    }
}
