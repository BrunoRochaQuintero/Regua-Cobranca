using Microsoft.AspNetCore.Mvc;
using ReguaCobranca.Api.DTOs;
using ReguaCobranca.Api.Services;

namespace ReguaCobranca.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TitulosController : ControllerBase
{
    private readonly TituloService _service;

    public TitulosController(TituloService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginadoDto<TituloResumoDto>>> GetTitulos(
        [FromQuery] string? faixaAtraso,
        [FromQuery] string? status = "Aberto",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var resultado = await _service.ListarPaginadoAsync(faixaAtraso, status, page, pageSize);
        return Ok(resultado);
    }

    [HttpGet("{id:int}/historico")]
    public async Task<ActionResult<List<HistoricoAcionamentoDto>>> GetHistorico(int id)
    {
        var historico = await _service.ListarHistoricoAsync(id);
        return Ok(historico);
    }

    [HttpPost("{id:int}/acionamentos")]
    public async Task<ActionResult<HistoricoAcionamentoDto>> PostAcionamento(
        int id,
        [FromBody] CriarAcionamentoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Canal) || string.IsNullOrWhiteSpace(dto.Observacao))
        {
            return BadRequest("Canal e observação são obrigatórios.");
        }

        var criado = await _service.RegistrarAcionamentoAsync(id, dto);
        if (criado is null) return NotFound("Título não encontrado.");

        return CreatedAtAction(nameof(GetHistorico), new { id }, criado);
    }

    [HttpGet("exportar-csv")]
    public async Task<IActionResult> ExportarCsv(
        [FromQuery] string? faixaAtraso,
        [FromQuery] string? status = "Aberto")
    {
        var arquivoBytes = await _service.ExportarCsvAsync(faixaAtraso, status);
        var nomeArquivo = $"regua-cobranca-{DateTime.Now:yyyyMMdd-HHmm}.csv";
        return File(arquivoBytes, "text/csv; charset=utf-8", nomeArquivo);
    }
}