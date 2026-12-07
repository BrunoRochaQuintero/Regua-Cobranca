using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ReguaCobranca.Api.Data;
using ReguaCobranca.Api.DTOs;
using ReguaCobranca.Api.Models;

namespace ReguaCobranca.Api.Services;

public class TituloService
{
    private readonly AppDbContext _context;

    public TituloService(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<Titulo> CriarQueryBase(string? faixaAtraso, string? status)
    {
        var hoje = DateTime.UtcNow.Date;

        var query = _context.Titulos
            .AsNoTracking()
            .Include(t => t.Cliente)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "Todos")
        {
            query = query.Where(t => t.Status == status);
        }

        return faixaAtraso switch
        {
            "1-30"  => query.Where(t => t.DataVencimento >= hoje.AddDays(-30) && t.DataVencimento <= hoje.AddDays(-1)),
            "31-60" => query.Where(t => t.DataVencimento >= hoje.AddDays(-60) && t.DataVencimento <= hoje.AddDays(-31)),
            "61-90" => query.Where(t => t.DataVencimento >= hoje.AddDays(-90) && t.DataVencimento <= hoje.AddDays(-61)),
            "90+"   => query.Where(t => t.DataVencimento < hoje.AddDays(-90)),
            _       => query
        };
    }

    public async Task<ResultadoPaginadoDto<TituloResumoDto>> ListarPaginadoAsync(
        string? faixaAtraso,
        string? status = "Aberto",
        int page = 1,
        int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var hoje = DateTime.UtcNow.Date;
        var query = CriarQueryBase(faixaAtraso, status);

        var totalItens = await query.CountAsync();
        var totalPaginas = (int)Math.Ceiling(totalItens / (double)pageSize);

        var itens = await query
            .OrderBy(t => t.DataVencimento)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TituloResumoDto(
                t.Id,
                t.NumeroDocumento,
                t.Cliente.Nome,
                t.Cliente.CpfCnpj,
                t.Cliente.Telefone,
                t.ValorOriginal,
                t.DataVencimento,
                t.DataVencimento < hoje ? EF.Functions.DateDiffDay(t.DataVencimento, hoje) : 0,
                t.Status
            ))
            .ToListAsync();

        return new ResultadoPaginadoDto<TituloResumoDto>(itens, totalItens, page, pageSize, totalPaginas);
    }

    public async Task<List<HistoricoAcionamentoDto>> ListarHistoricoAsync(int tituloId)
    {
        return await _context.HistoricosAcionamento
            .AsNoTracking()
            .Where(h => h.TituloId == tituloId)
            .OrderByDescending(h => h.DataRegistro)
            .Select(h => new HistoricoAcionamentoDto(
                h.Id,
                h.DataRegistro,
                h.Canal,
                h.Observacao,
                h.PropostaSimulada
            ))
            .ToListAsync();
    }

    public async Task<HistoricoAcionamentoDto?> RegistrarAcionamentoAsync(int tituloId, CriarAcionamentoDto dto)
    {
        var titulo = await _context.Titulos.FindAsync(tituloId);
        if (titulo is null) return null;

        var acionamento = new HistoricoAcionamento
        {
            TituloId = tituloId,
            DataRegistro = DateTime.UtcNow,
            Canal = dto.Canal,
            Observacao = dto.Observacao,
            PropostaSimulada = dto.PropostaSimulada
        };

        _context.HistoricosAcionamento.Add(acionamento);

        if (dto.MarcarComoNegociado && titulo.Status == "Aberto")
        {
            titulo.Status = "Negociado";
        }

        await _context.SaveChangesAsync();

        return new HistoricoAcionamentoDto(
            acionamento.Id,
            acionamento.DataRegistro,
            acionamento.Canal,
            acionamento.Observacao,
            acionamento.PropostaSimulada
        );
    }

    public async Task<byte[]> ExportarCsvAsync(string? faixaAtraso, string? status = "Aberto")
    {
        var hoje = DateTime.UtcNow.Date;
        var titulos = await CriarQueryBase(faixaAtraso, status)
            .OrderBy(t => t.DataVencimento)
            .Select(t => new TituloResumoDto(
                t.Id,
                t.NumeroDocumento,
                t.Cliente.Nome,
                t.Cliente.CpfCnpj,
                t.Cliente.Telefone,
                t.ValorOriginal,
                t.DataVencimento,
                t.DataVencimento < hoje ? EF.Functions.DateDiffDay(t.DataVencimento, hoje) : 0,
                t.Status
            ))
            .ToListAsync();

        var culturaPtBr = new CultureInfo("pt-BR");

        var sb = new StringBuilder();
        sb.AppendLine("Documento;Cliente;CPF/CNPJ;Telefone;Valor Original;Vencimento;Dias Atraso;Status");

        foreach (var t in titulos)
        {
            var valorFormatado = t.ValorOriginal.ToString("F2", culturaPtBr);
            var vencimentoFormatado = t.DataVencimento.ToString("dd/MM/yyyy");
            sb.AppendLine($"{t.NumeroDocumento};{t.ClienteNome};{t.CpfCnpj};{t.Telefone};{valorFormatado};{vencimentoFormatado};{t.DiasAtraso};{t.Status}");
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var csvBytes = Encoding.UTF8.GetBytes(sb.ToString());
        return preamble.Concat(csvBytes).ToArray();
    }
}