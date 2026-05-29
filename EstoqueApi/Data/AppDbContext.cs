using Microsoft.EntityFrameworkCore;
using EstoqueApi.Models;

namespace EstoqueApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Movimentacao> Movimentacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(e =>
        {
            e.HasIndex(p => p.SKU).IsUnique();
            e.Property(p => p.Preco).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Movimentacao>(e =>
        {
            e.HasOne(m => m.Produto)
             .WithMany()
             .HasForeignKey(m => m.ProdutoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Produto>().HasData(
            new Produto { Id = 1, Nome = "Notebook Dell", Descricao = "Notebook i5 16GB", Categoria = "Eletronicos", SKU = "NOTE-001", Preco = 3500m, QuantidadeEstoque = 10, EstoqueMinimo = 3 },
            new Produto { Id = 2, Nome = "Mouse Logitech", Descricao = "Mouse sem fio", Categoria = "Perifericos", SKU = "MOUS-001", Preco = 120m, QuantidadeEstoque = 4, EstoqueMinimo = 5 },
            new Produto { Id = 3, Nome = "Teclado Mecanico", Descricao = "Teclado RGB", Categoria = "Perifericos", SKU = "TECL-001", Preco = 280m, QuantidadeEstoque = 15, EstoqueMinimo = 5 }
        );
    }
}
