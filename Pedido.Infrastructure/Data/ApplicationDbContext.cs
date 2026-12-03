using Microsoft.EntityFrameworkCore;
using PedidoEntity = Pedido.Domain.Entites.Pedido;

namespace Pedido.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<PedidoEntity> Pedidos { get; set; }
}

