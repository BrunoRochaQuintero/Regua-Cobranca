using System.ComponentModel.DataAnnotations;

namespace ReguaCobranca.Api.Models;

public class HistoricoAcionamento
{
    public int Id { get; set; }

    public int TituloId { get; set; }
    public Titulo Titulo { get; set; } = null!;

    public DateTime DataRegistro { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(30)]
    public string Canal { get; set; } = string.Empty; // WhatsApp, Telefone, E-mail

    [Required, MaxLength(500)]
    public string Observacao { get; set; } = string.Empty;

    public decimal? PropostaSimulada { get; set; }
}