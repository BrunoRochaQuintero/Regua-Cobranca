using ReguaCobranca.Api.Models;

namespace ReguaCobranca.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Clientes.Any()) return; // Evita duplicar dados se já existirem

        var hoje = DateTime.UtcNow.Date;

        var clientes = new List<Cliente>
        {
            new()
            {
                Nome = "Comercial Almeida Ltda",
                CpfCnpj = "12.345.678/0001-90",
                Telefone = "(11) 98765-4321",
                Email = "financeiro@almeida.com.br",
                Titulos = new List<Titulo>
                {
                    new() { NumeroDocumento = "NF-1001", ValorOriginal = 1250.00m, DataVencimento = hoje.AddDays(-12), Status = "Aberto" },
                    new() { NumeroDocumento = "NF-1045", ValorOriginal = 3400.50m, DataVencimento = hoje.AddDays(-45), Status = "Aberto" }
                }
            },
            new()
            {
                Nome = "Mariana Costa Silva",
                CpfCnpj = "345.678.901-22",
                Telefone = "(18) 99123-4567",
                Email = "mariana.costa@email.com",
                Titulos = new List<Titulo>
                {
                    new() { NumeroDocumento = "BOL-2089", ValorOriginal = 680.00m, DataVencimento = hoje.AddDays(-74), Status = "Aberto" }
                }
            },
            new()
            {
                Nome = "Construtora Horizonte S/A",
                CpfCnpj = "98.765.432/0001-10",
                Telefone = "(11) 3344-5566",
                Email = "contasapagar@horizonte.com.br",
                Titulos = new List<Titulo>
                {
                    new() { NumeroDocumento = "NF-0890", ValorOriginal = 8950.00m, DataVencimento = hoje.AddDays(-115), Status = "Aberto" }
                }
            }
        };

        context.Clientes.AddRange(clientes);
        context.SaveChanges();
    }
}