# Painel Web de Régua de Cobrança e Negociação

Aplicação full-stack desenvolvida para gestão de inadimplência, priorização de carteira por faixa de atraso, simulação interativa de acordos financeiros, registo de histórico de acionamentos e exportação de relatórios em CSV.

## Arquitetura e Tecnologias

- **Backend:** C# (.NET 10 Web API), Entity Framework Core, arquitetura em camadas (`Controllers`, `Services`, `DTOs`, `Models`, `Data`) e tratamento global de exceções (`IExceptionHandler` / `ProblemDetails`).
- **Base de Dados:** SQL Server 2022 em container Docker, com precisão monetária garantida (`DECIMAL(18,2)`) e consultas paginadas diretamente no servidor (`Skip`/`Take`).
- **Frontend:** HTML5 semântico, CSS3 (Grid/Flexbox e `<dialog>` nativo) e JavaScript ES6+ modular (`Fetch API`) sem dependências de frameworks externos.

## Funcionalidades

- **Filtro por Régua de Atraso:** Segmentação de títulos vencidos em faixas (`1-30`, `31-60`, `61-90` e `90+` dias) traduzidas em intervalos de data no SQL Server.
- **Calculadora Interativa de Acordos:** Simulação em tempo real de multa, juros proporcionais aos dias de atraso e desconto sobre juros.
- **Histórico de Acionamentos:** Registo cronológico de contactos realizados (WhatsApp, Telefone, E-mail) com atualização automática do estado do título para *Negociado*.
- **Exportação CSV:** Geração de ficheiro `.csv` em memória com codificação UTF-8 BOM para compatibilidade direta com Microsoft Excel.

## Como Executar Localmente

### Pré-requisitos
- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 1. Subir o SQL Server via Docker
Na raiz do repositório, inicie o container da base de dados:
```bash
docker compose up -d