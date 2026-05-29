using Microsoft.EntityFrameworkCore;
using EstoqueApi.Data;
using EstoqueApi.DTOs;
using EstoqueApi.Models;

namespace EstoqueApi.Services;

public class ProdutoService
{
    private readonly AppDbContext _db;

    public ProdutoService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProdutoResponseDto>> ListarAsync(
        string? categoria, bool? estoqueBaixo, bool? ativo, string? busca)
    {
        var query = _db.Produtos.AsQueryable();

        if (!string.IsNullOrEmpty(categoria))
            query = query.Where(p => p.Categoria == categoria);
        if (ativo.HasValue)
            query = query.Where(p => p.Ativo == ativo.Value);
        if (!string.IsNullOrEmpty(busca))
            query = query.Where(p => p.Nome.Contains(busca) || p.SKU.Contains(busca));

        var lista = await query.OrderBy(p => p.Nome).ToListAsync();

        if (estoqueBaixo == true)
            lista = lista.Where(p => p.EstoqueBaixo).ToList();

        return lista.Select(ToDto).ToList();
    }

    public async Task<ProdutoResponseDto?> ObterPorIdAsync(int id)
    {
        var produto = await _db.Produtos.FindAsync(id);
        return produto is null ? null : ToDto(produto);
    }

    public async Task<(ProdutoResponseDto? dto, string? erro)> CriarAsync(ProdutoCreateDto dto)
    {
        if (await _db.Produtos.AnyAsync(p => p.SKU == dto.SKU))
            return (null, $"SKU '{dto.SKU}' ja esta em uso.");

        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Categoria = dto.Categoria,
            SKU = dto.SKU,
            Preco = dto.Preco,
            QuantidadeEstoque = dto.QuantidadeEstoque,
            EstoqueMinimo = dto.EstoqueMinimo,
        };

        _db.Produtos.Add(produto);
        await _db.SaveChangesAsync();
        return (ToDto(produto), null);
    }

    public async Task<(ProdutoResponseDto? dto, string? erro)> AtualizarAsync(int id, ProdutoUpdateDto dto)
    {
        var produto = await _db.Produtos.FindAsync(id);
        if (produto is null) return (null, "Produto nao encontrado.");

        if (dto.Nome is not null) produto.Nome = dto.Nome;
        if (dto.Descricao is not null) produto.Descricao = dto.Descricao;
        if (dto.Categoria is not null) produto.Categoria = dto.Categoria;
        if (dto.Preco.HasValue) produto.Preco = dto.Preco.Value;
        if (dto.EstoqueMinimo.HasValue) produto.EstoqueMinimo = dto.EstoqueMinimo.Value;
        if (dto.Ativo.HasValue) produto.Ativo = dto.Ativo.Value;
        produto.AtualizadoEm = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return (ToDto(produto), null);
    }

    public async Task<bool> DeletarAsync(int id)
    {
        var produto = await _db.Produtos.FindAsync(id);
        if (produto is null) return false;
        _db.Produtos.Remove(produto);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<(MovimentacaoResponseDto? dto, string? erro)> MovimentarAsync(int id, MovimentacaoDto dto)
    {
        var produto = await _db.Produtos.FindAsync(id);
        if (produto is null) return (null, "Produto nao encontrado.");

        var tipo = dto.Tipo.ToLower() switch
        {
            "entrada" => TipoMovimentacao.Entrada,
            "saida"   => TipoMovimentacao.Saida,
            "ajuste"  => TipoMovimentacao.Ajuste,
            _         => (TipoMovimentacao?)null
        };

        if (tipo is null) return (null, "Tipo invalido. Use: entrada, saida ou ajuste.");

        int estoqueAnterior = produto.QuantidadeEstoque;

        produto.QuantidadeEstoque = tipo switch
        {
            TipoMovimentacao.Entrada => produto.QuantidadeEstoque + dto.Quantidade,
            TipoMovimentacao.Saida   => produto.QuantidadeEstoque - dto.Quantidade,
            TipoMovimentacao.Ajuste  => dto.Quantidade,
            _ => produto.QuantidadeEstoque
        };

        if (produto.QuantidadeEstoque < 0)
            return (null, $"Estoque insuficiente. Atual: {estoqueAnterior}");

        produto.AtualizadoEm = DateTime.UtcNow;

        var mov = new Movimentacao
        {
            ProdutoId = id,
            Tipo = tipo.Value,
            Quantidade = dto.Quantidade,
            EstoqueAnterior = estoqueAnterior,
            EstoqueAtual = produto.QuantidadeEstoque,
            Observacao = dto.Observacao,
        };

        _db.Movimentacoes.Add(mov);
        await _db.SaveChangesAsync();

        return (new MovimentacaoResponseDto(
            mov.Id, id, produto.Nome, tipo.Value.ToString(),
            dto.Quantidade, estoqueAnterior, produto.QuantidadeEstoque,
            dto.Observacao, mov.CriadoEm), null);
    }

    public async Task<List<MovimentacaoResponseDto>> HistoricoAsync(int id)
    {
        return await _db.Movimentacoes
            .Include(m => m.Produto)
            .Where(m => m.ProdutoId == id)
            .OrderByDescending(m => m.CriadoEm)
            .Select(m => new MovimentacaoResponseDto(
                m.Id, m.ProdutoId, m.Produto.Nome, m.Tipo.ToString(),
                m.Quantidade, m.EstoqueAnterior, m.EstoqueAtual,
                m.Observacao, m.CriadoEm))
            .ToListAsync();
    }

    public async Task<object> EstatisticasAsync()
    {
        var produtos = await _db.Produtos.ToListAsync();
        return new
        {
            TotalProdutos = produtos.Count,
            ProdutosAtivos = produtos.Count(p => p.Ativo),
            ProdutosEstoqueBaixo = produtos.Count(p => p.EstoqueBaixo && p.Ativo),
            ValorTotalEstoque = produtos.Sum(p => p.Preco * p.QuantidadeEstoque),
            Categorias = produtos.GroupBy(p => p.Categoria)
                .Select(g => new { Categoria = g.Key, Quantidade = g.Count() })
        };
    }

    private static ProdutoResponseDto ToDto(Produto p) => new(
        p.Id, p.Nome, p.Descricao, p.Categoria, p.SKU,
        p.Preco, p.QuantidadeEstoque, p.EstoqueMinimo,
        p.EstoqueBaixo, p.Ativo, p.CriadoEm, p.AtualizadoEm);
}
