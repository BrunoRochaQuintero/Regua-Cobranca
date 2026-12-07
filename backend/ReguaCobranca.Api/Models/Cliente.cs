using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ReguaCobranca.Api.Models;

[Index(nameof(CpfCnpj), IsUnique = true)]
public class Cliente
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(18)]
    public string CpfCnpj { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefone { get; set; }

    [MaxLength(150)]
    public string? Email { get; set; }

    public List<Titulo> Titulos { get; set; } = new();
}