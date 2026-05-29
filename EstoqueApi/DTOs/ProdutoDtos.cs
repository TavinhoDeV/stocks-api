using System.ComponentModel.DataAnnotations;

namespace EstoqueApi.DTOs;

public record ProdutoCreateDto(
    [Required, MinLength(2)] string Nome,
    string Descricao,
    [Required] string Categoria,
    [Required] string SKU,
    [Range(0, double.MaxValue)] decimal Preco,
    [Range(0, int.MaxValue)] int QuantidadeEstoque,
    [Range(0, int.MaxValue)] int EstoqueMinimo
);

public record ProdutoUpdateDto(
    string? Nome,
    string? Descricao,
    string? Categoria,
    string? SKU,
    decimal? Preco,
    int? EstoqueMinimo,
    bool? Ativo
);

public record ProdutoResponseDto(
    int Id,
    string Nome,
    string Descricao,
    string Categoria,
    string SKU,
    decimal Preco,
    int QuantidadeEstoque,
    int EstoqueMinimo,
    bool EstoqueBaixo,
    bool Ativo,
    DateTime CriadoEm,
    DateTime AtualizadoEm
);

public record MovimentacaoDto(
    [Required] string Tipo,
    [Range(1, int.MaxValue)] int Quantidade,
    string Observacao
);

public record MovimentacaoResponseDto(
    int Id,
    int ProdutoId,
    string NomeProduto,
    string Tipo,
    int Quantidade,
    int EstoqueAnterior,
    int EstoqueAtual,
    string Observacao,
    DateTime CriadoEm
);
