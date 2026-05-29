namespace EstoqueApi.Models;

public enum TipoMovimentacao
{
    Entrada,
    Saida,
    Ajuste
}

public class Movimentacao
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;
    public TipoMovimentacao Tipo { get; set; }
    public int Quantidade { get; set; }
    public int EstoqueAnterior { get; set; }
    public int EstoqueAtual { get; set; }
    public string Observacao { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
