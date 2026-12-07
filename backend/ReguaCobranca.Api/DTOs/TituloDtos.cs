namespace ReguaCobranca.Api.DTOs;

public record TituloResumoDto(
    int Id,
    string NumeroDocumento,
    string ClienteNome,
    string CpfCnpj,
    string? Telefone,
    decimal ValorOriginal,
    DateTime DataVencimento,
    int DiasAtraso,
    string Status
);

public record HistoricoAcionamentoDto(
    int Id,
    DateTime DataRegistro,
    string Canal,
    string Observacao,
    decimal? PropostaSimulada
);

public record CriarAcionamentoDto(
    string Canal,
    string Observacao,
    decimal? PropostaSimulada,
    bool MarcarComoNegociado
);

public record ResultadoPaginadoDto<T>(
    List<T> Itens,
    int TotalItens,
    int PaginaAtual,
    int TamanhoPagina,
    int TotalPaginas
);