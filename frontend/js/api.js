const API_BASE_URL = 'http://localhost:5265/api/titulos';

export async function buscarTitulos(faixaAtraso = '', status = 'Aberto', page = 1, pageSize = 10) {
    const params = new URLSearchParams({ page, pageSize });
    if (faixaAtraso) params.append('faixaAtraso', faixaAtraso);
    if (status) params.append('status', status);

    const response = await fetch(`${API_BASE_URL}?${params.toString()}`);
    if (!response.ok) throw new Error('Erro ao carregar títulos da API.');
    return response.json();
}

export async function buscarHistorico(tituloId) {
    const response = await fetch(`${API_BASE_URL}/${tituloId}/historico`);
    if (!response.ok) throw new Error('Erro ao carregar histórico.');
    return response.json();
}

export async function registrarAcionamento(tituloId, payload) {
    const response = await fetch(`${API_BASE_URL}/${tituloId}/acionamentos`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    });
    if (!response.ok) throw new Error('Falha ao salvar acionamento.');
    return response.json();
}

export function obterUrlExportacaoCsv(faixaAtraso = '', status = 'Aberto') {
    const params = new URLSearchParams();
    if (faixaAtraso) params.append('faixaAtraso', faixaAtraso);
    if (status) params.append('status', status);
    return `${API_BASE_URL}/exportar-csv?${params.toString()}`;
}