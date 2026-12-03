using Xunit;
using PedidoEntity = Pedido.Domain.Entites.Pedido;
using Pedido.Domain.Enums;

namespace Pedido.Tests.Domain;

public class PedidoTests
{
    [Fact]
    public void CriarPedido_ComDadosValidos_DeveCriarPedido()
    {
        //Arrange
        var cliente = "Rafael Iuri";
        var valor = 100.50m;

        //Act
        var pedido = new PedidoEntity(cliente, valor);

        //Asert
        Assert.Equal(cliente, pedido.Cliente);
        Assert.Equal(valor, pedido.Valor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CriarPedido_ComValorInvalido_DeveLancarExcecao(decimal valor)
    {
        //Arrange
        var cliente = "Rafael Iuri";

        //Act
        var acao = () => new PedidoEntity(cliente, valor);

        //Assert
        Assert.Throws<ArgumentException>(acao);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CriarPedido_ComClienteInvalido_DeveLancarExcecao(string? cliente)
    {
        //Arrange
        var valor = 100.50m;

        //Act
        var acao = () => new PedidoEntity(cliente!, valor);

        //Assert
        Assert.Throws<ArgumentException>(acao);
    }

    [Fact]
    public void AprovarPedido_PedidoPendente_DeveAlterarStatusParaAprovado()
    {
        //Arrange
        var pedido = new PedidoEntity("Rafael Iuri", 150m);

        //Act
        pedido.Aprovar();

        //Assert
        Assert.Equal(StatusPedido.Aprovado, pedido.Status);
    }

    [Fact]
    public void AprovarPedido_JaAprovado_DeveLancarExcecao()
    {
        //Arrange
        var pedido = new PedidoEntity("Rafael Iuri", 150m);
        pedido.Aprovar();

        //Act
        var acao = () => pedido.Aprovar();

        //Assert
        Assert.Throws<InvalidOperationException>(acao);
    }

    [Fact]
    public void CancelarPedido_PedidoPendente_DeveAlterarStatusParaCancelado()
    {
        //Arange
        var pedido = new PedidoEntity("Rafael Iuri", 150m);

        //Act
        pedido.Cancelar();

        //Assert
        Assert.Equal(StatusPedido.Cancelado, pedido.Status);
    }

    [Fact]
    public void CancelarPedido_JaCancelado_DeveLancarExcecao()
    {
        //Arrange
        var pedido = new PedidoEntity("Rafael Iuri", 150m);
        pedido.Cancelar();
        //Act
        var acao = () => pedido.Cancelar();
        //Assert
        Assert.Throws<InvalidOperationException>(acao);
    }
}
