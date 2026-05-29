using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EstoqueApi.DTOs;
using EstoqueApi.Services;

namespace EstoqueApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _service;

    public ProdutosController(ProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Listar(
        [FromQuery] string? categoria,
        [FromQuery] bool? estoqueBaixo,
        [FromQuery] bool? ativo,
        [FromQuery] string? busca)
    {
        var lista = await _service.ListarAsync(categoria, estoqueBaixo, ativo, busca);
        return Ok(lista);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        return produto is null ? NotFound(new { erro = "Produto nao encontrado." }) : Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] ProdutoCreateDto dto)
    {
        var (produto, erro) = await _service.CriarAsync(dto);
        if (erro is not null) return BadRequest(new { erro });
        return CreatedAtAction(nameof(ObterPorId), new { id = produto!.Id }, produto);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoUpdateDto dto)
    {
        var (produto, erro) = await _service.AtualizarAsync(id, dto);
        if (erro is not null) return NotFound(new { erro });
        return Ok(produto);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Deletar(int id)
    {
        var deletado = await _service.DeletarAsync(id);
        return deletado ? NoContent() : NotFound(new { erro = "Produto nao encontrado." });
    }

    [HttpPost("{id}/movimentar")]
    public async Task<IActionResult> Movimentar(int id, [FromBody] MovimentacaoDto dto)
    {
        var (mov, erro) = await _service.MovimentarAsync(id, dto);
        if (erro is not null) return BadRequest(new { erro });
        return Ok(mov);
    }

    [HttpGet("{id}/historico")]
    [AllowAnonymous]
    public async Task<IActionResult> Historico(int id)
    {
        var historico = await _service.HistoricoAsync(id);
        return Ok(historico);
    }

    [HttpGet("estatisticas")]
    [AllowAnonymous]
    public async Task<IActionResult> Estatisticas()
    {
        var stats = await _service.EstatisticasAsync();
        return Ok(stats);
    }
}
