namespace PizzariaByte.Regras;

// Aula 3. O código herdado da aula 1 (o Calc), limpo:
// nomes claros, métodos pequenos, cada regra num lugar só
// (Cardapio, Cupom e Entrega) e erros que não ficam escondidos.
public static class Caixa
{
    public static decimal FecharPedido(Pedido pedido)
    {
        if (pedido.Itens.Count == 0)
            throw new InvalidOperationException(
                "O pedido não tem itens.");

        decimal total = SomarItens(pedido.Itens);
        total = Cupom.Aplicar(total, pedido.Cupom);
        if (pedido.EhEntrega)
            total += Entrega.CalcularTaxa(
                total, pedido.Hora);
        return total;
    }

    static decimal SomarItens(List<string> itens)
    {
        decimal soma = 0;
        foreach (string item in itens)
            soma += Cardapio.BuscarPreco(item);
        return soma;
    }
}
