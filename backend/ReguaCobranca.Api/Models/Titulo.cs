using System.ComponentModel.DataAnnotations;

namespace ReguaCobranca.Api.Models;

public class Titulo
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    [Required, MaxLength(50)]
    public string NumeroDocumento { get; set; } = string.Empty;

    public decimal ValorOriginal { get; set; }
    public DateTime DataVencimento { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Aberto"; // Aberto, Negociado, Pago

    public List<HistoricoAcionamento> Historicos { get; set; } = new();

    public int DiasAtraso => Status == "Aberto" && DateTime.UtcNow.Date > DataVencimento.Date
        ? (DateTime.UtcNow.Date - DataVencimento.Date).Days
        : 0;
}