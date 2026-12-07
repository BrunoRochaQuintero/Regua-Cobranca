export function simularAcordo({ valorOriginal, diasAtraso, percentualMulta = 2, jurosMes = 1, descontoJuros = 0 }) {
    if (diasAtraso <= 0) {
        return { multa: 0, juros: 0, desconto: 0, valorFinal: valorOriginal };
    }

    const multa = valorOriginal * (percentualMulta / 100);
    const jurosBruto = valorOriginal * ((jurosMes / 100) / 30) * diasAtraso;
    const valorDesconto = jurosBruto * (descontoJuros / 100);
    const jurosLiquido = jurosBruto - valorDesconto;
    const valorFinal = Number((valorOriginal + multa + jurosLiquido).toFixed(2));

    return {
        multa: Number(multa.toFixed(2)),
        juros: Number(jurosLiquido.toFixed(2)),
        desconto: Number(valorDesconto.toFixed(2)),
        valorFinal
    };
}

export function formatarMoeda(valor) {
    return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(valor);
}