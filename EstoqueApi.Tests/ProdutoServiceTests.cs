using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using EstoqueApi.Data;
using EstoqueApi.DTOs;
using EstoqueApi.Services;

namespace EstoqueApi.Tests;

public class ProdutoServiceTests
{
    private AppDbContext CriarDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Criar_DeveRetornarProduto_QuandoDadosValidos()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var dto = new ProdutoCreateDto("Notebook", "Desc", "Eletronicos", "SKU-001", 3000m, 10, 3);

        var (produto, erro) = await service.CriarAsync(dto);

        erro.Should().BeNull();
        produto.Should().NotBeNull();
        produto!.Nome.Should().Be("Notebook");
        produto.SKU.Should().Be("SKU-001");
    }

    [Fact]
    public async Task Criar_DeveRetornarErro_QuandoSKUDuplicado()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var dto = new ProdutoCreateDto("Produto A", "Desc", "Cat", "SKU-DUP", 100m, 5, 1);
        await service.CriarAsync(dto);

        var (produto, erro) = await service.CriarAsync(dto);

        produto.Should().BeNull();
        erro.Should().Contain("SKU");
    }

    [Fact]
    public async Task Listar_DeveRetornarTodos_SemFiltros()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        await service.CriarAsync(new("Produto 1", "", "Cat A", "SKU-1", 10m, 5, 2));
        await service.CriarAsync(new("Produto 2", "", "Cat B", "SKU-2", 20m, 8, 2));

        var lista = await service.ListarAsync(null, null, null, null);

        lista.Should().HaveCount(2);
    }

    [Fact]
    public async Task Listar_DeveFiltrarPorCategoria()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        await service.CriarAsync(new("P1", "", "Eletronicos", "SKU-E1", 100m, 5, 2));
        await service.CriarAsync(new("P2", "", "Perifericos", "SKU-P1", 50m, 3, 2));

        var lista = await service.ListarAsync("Eletronicos", null, null, null);

        lista.Should().HaveCount(1);
        lista[0].Categoria.Should().Be("Eletronicos");
    }

    [Fact]
    public async Task Listar_DeveFiltrarEstoqueBaixo()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        await service.CriarAsync(new("Normal", "", "Cat", "SKU-N", 10m, 10, 3));
        await service.CriarAsync(new("Baixo", "", "Cat", "SKU-B", 10m, 2, 5));

        var lista = await service.ListarAsync(null, true, null, null);

        lista.Should().HaveCount(1);
        lista[0].EstoqueBaixo.Should().BeTrue();
    }

    [Fact]
    public async Task Atualizar_DeveAlterarCampos_QuandoProdutoExiste()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var (criado, _) = await service.CriarAsync(new("Original", "", "Cat", "SKU-U1", 100m, 5, 2));

        var (atualizado, erro) = await service.AtualizarAsync(criado!.Id, new("Atualizado", null, null, null, null, null, null));

        erro.Should().BeNull();
        atualizado!.Nome.Should().Be("Atualizado");
    }

    [Fact]
    public async Task Atualizar_DeveRetornarErro_QuandoProdutoNaoExiste()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);

        var (_, erro) = await service.AtualizarAsync(9999, new("X", null, null, null, null, null, null));

        erro.Should().NotBeNull();
    }

    [Fact]
    public async Task Deletar_DeveRetornarTrue_QuandoProdutoExiste()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var (criado, _) = await service.CriarAsync(new("P", "", "C", "SKU-D1", 10m, 5, 2));

        var resultado = await service.DeletarAsync(criado!.Id);

        resultado.Should().BeTrue();
    }

    [Fact]
    public async Task Deletar_DeveRetornarFalse_QuandoProdutoNaoExiste()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);

        var resultado = await service.DeletarAsync(9999);

        resultado.Should().BeFalse();
    }

    [Fact]
    public async Task Movimentar_Entrada_DeveIncrementarEstoque()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var (criado, _) = await service.CriarAsync(new("P", "", "C", "SKU-M1", 10m, 5, 2));

        var (mov, erro) = await service.MovimentarAsync(criado!.Id, new("entrada", 10, "Reposicao"));

        erro.Should().BeNull();
        mov!.EstoqueAtual.Should().Be(15);
    }

    [Fact]
    public async Task Movimentar_Saida_DeveDecrementarEstoque()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var (criado, _) = await service.CriarAsync(new("P", "", "C", "SKU-M2", 10m, 10, 2));

        var (mov, erro) = await service.MovimentarAsync(criado!.Id, new("saida", 3, "Venda"));

        erro.Should().BeNull();
        mov!.EstoqueAtual.Should().Be(7);
    }

    [Fact]
    public async Task Movimentar_Saida_DeveRetornarErro_QuandoEstoqueInsuficiente()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var (criado, _) = await service.CriarAsync(new("P", "", "C", "SKU-M3", 10m, 2, 1));

        var (_, erro) = await service.MovimentarAsync(criado!.Id, new("saida", 10, ""));

        erro.Should().Contain("insuficiente");
    }

    [Fact]
    public async Task Movimentar_TipoInvalido_DeveRetornarErro()
    {
        var db = CriarDb();
        var service = new ProdutoService(db);
        var (criado, _) = await service.CriarAsync(new("P", "", "C", "SKU-M4", 10m, 5, 2));

        var (_, erro) = await service.MovimentarAsync(criado!.Id, new("invalido", 5, ""));

        erro.Should().Contain("invalido");
    }
}
