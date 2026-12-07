import { buscarTitulos, buscarHistorico, registrarAcionamento, obterUrlExportacaoCsv } from './api.js';
import { simularAcordo, formatarMoeda } from './calculadora.js';

let tituloSelecionado = null;
let ultimaPropostaCalculada = 0;
let paginaAtual = 1;
let totalPaginas = 1;

const tbody = document.getElementById('tabelaTitulos');
const filtroFaixa = document.getElementById('filtroFaixa');
const filtroStatus = document.getElementById('filtroStatus');
const totalFiltradoEl = document.getElementById('totalFiltrado');
const modal = document.getElementById('modalNegociacao');

const infoPaginacaoEl = document.getElementById('infoPaginacao');
const btnAnterior = document.getElementById('btnPaginaAnterior');
const btnProxima = document.getElementById('btnProximaPagina');

async function carregarPainel(page = 1) {
    try {
        const resultado = await buscarTitulos(filtroFaixa.value, filtroStatus.value, page);
        paginaAtual = resultado.paginaAtual;
        totalPaginas = Math.max(1, resultado.totalPaginas);

        renderizarTabela(resultado.itens);
        atualizarControlesPaginacao(resultado.totalItens);
    } catch (erro) {
        tbody.innerHTML = `<tr><td colspan="8" class="empty-state">${erro.message}</td></tr>`;
    }
}

function atualizarControlesPaginacao(totalItens) {
    infoPaginacaoEl.textContent = `Página ${paginaAtual} de ${totalPaginas} (${totalItens} registro${totalItens === 1 ? '' : 's'})`;
    btnAnterior.disabled = paginaAtual <= 1;
    btnProxima.disabled = paginaAtual >= totalPaginas;
}

function obterBadgeAtraso(dias) {
    if (dias <= 30) return `<span class="badge badge-low">${dias} dias</span>`;
    if (dias <= 60) return `<span class="badge badge-mid">${dias} dias</span>`;
    return `<span class="badge badge-high">${dias} dias</span>`;
}

function renderizarTabela(titulos) {
    const soma = titulos.reduce((acc, t) => acc + t.valorOriginal, 0);
    totalFiltradoEl.textContent = formatarMoeda(soma);

    if (titulos.length === 0) {
        tbody.innerHTML = `<tr><td colspan="8" class="empty-state">Nenhum título encontrado para os filtros selecionados.</td></tr>`;
        return;
    }

    tbody.innerHTML = titulos.map(t => `
        <tr>
            <td><strong>${t.numeroDocumento}</strong></td>
            <td>${t.clienteNome}</td>
            <td>${t.cpfCnpj}</td>
            <td>${new Date(t.dataVencimento).toLocaleDateString('pt-BR', { timeZone: 'UTC' })}</td>
            <td>${obterBadgeAtraso(t.diasAtraso)}</td>
            <td>${formatarMoeda(t.valorOriginal)}</td>
            <td><span class="badge badge-status">${t.status}</span></td>
            <td>
                <button class="btn btn-primary btn-negociar" data-titulo='${JSON.stringify(t)}'>
                    Negociar
                </button>
            </td>
        </tr>
    `).join('');

    document.querySelectorAll('.btn-negociar').forEach(btn => {
        btn.addEventListener('click', () => abrirModal(JSON.parse(btn.dataset.titulo)));
    });
}

async function abrirModal(titulo) {
    tituloSelecionado = titulo;
    document.getElementById('modalTituloDoc').textContent = `Negociar ${titulo.numeroDocumento}`;
    document.getElementById('modalClienteInfo').textContent = `${titulo.clienteNome} • ${titulo.cpfCnpj} • ${titulo.telefone || 'Sem telefone'}`;

    document.getElementById('inputMulta').value = 2;
    document.getElementById('inputJuros').value = 1;
    document.getElementById('inputDesconto').value = 0;
    document.getElementById('inputObservacao').value = '';
    document.getElementById('inputMarcarNegociado').checked = false;

    recalcularSimulacao();
    modal.showModal();
    await carregarHistorico(titulo.id);
}

function recalcularSimulacao() {
    if (!tituloSelecionado) return;

    const resultado = simularAcordo({
        valorOriginal: tituloSelecionado.valorOriginal,
        diasAtraso: tituloSelecionado.diasAtraso,
        percentualMulta: Number(document.getElementById('inputMulta').value),
        jurosMes: Number(document.getElementById('inputJuros').value),
        descontoJuros: Number(document.getElementById('inputDesconto').value)
    });

    ultimaPropostaCalculada = resultado.valorFinal;

    document.getElementById('resOriginal').textContent = formatarMoeda(tituloSelecionado.valorOriginal);
    document.getElementById('resEncargos').textContent = formatarMoeda(resultado.multa + resultado.juros);
    document.getElementById('resDesconto').textContent = `- ${formatarMoeda(resultado.desconto)}`;
    document.getElementById('resFinal').textContent = formatarMoeda(resultado.valorFinal);
}

async function carregarHistorico(tituloId) {
    const lista = document.getElementById('listaHistorico');
    lista.innerHTML = '<li>Carregando histórico...</li>';

    const historico = await buscarHistorico(tituloId);
    if (historico.length === 0) {
        lista.innerHTML = '<li>Nenhum acionamento registrado para este título.</li>';
        return;
    }

    lista.innerHTML = historico.map(h => `
        <li>
            <small>${new Date(h.dataRegistro).toLocaleString('pt-BR')} • Canal: <strong>${h.canal}</strong>
            ${h.propostaSimulada ? ` • Proposta: <strong>${formatarMoeda(h.propostaSimulada)}</strong>` : ''}</small>
            ${h.observacao}
        </li>
    `).join('');
}

// Eventos
filtroFaixa.addEventListener('change', () => carregarPainel(1));
filtroStatus.addEventListener('change', () => carregarPainel(1));

btnAnterior.addEventListener('click', () => {
    if (paginaAtual > 1) carregarPainel(paginaAtual - 1);
});

btnProxima.addEventListener('click', () => {
    if (paginaAtual < totalPaginas) carregarPainel(paginaAtual + 1);
});

['inputMulta', 'inputJuros', 'inputDesconto'].forEach(id => {
    document.getElementById(id).addEventListener('input', recalcularSimulacao);
});

document.getElementById('btnFecharModal').addEventListener('click', () => modal.close());

document.getElementById('btnExportarCsv').addEventListener('click', () => {
    window.location.href = obterUrlExportacaoCsv(filtroFaixa.value, filtroStatus.value);
});

document.getElementById('formAcionamento').addEventListener('submit', async (e) => {
    e.preventDefault();
    if (!tituloSelecionado) return;

    await registrarAcionamento(tituloSelecionado.id, {
        canal: document.getElementById('inputCanal').value,
        observacao: document.getElementById('inputObservacao').value,
        propostaSimulada: ultimaPropostaCalculada,
        marcarComoNegociado: document.getElementById('inputMarcarNegociado').checked
    });

    document.getElementById('inputObservacao').value = '';
    await carregarHistorico(tituloSelecionado.id);
    await carregarPainel(paginaAtual);
});

// Inicialização
carregarPainel(1);