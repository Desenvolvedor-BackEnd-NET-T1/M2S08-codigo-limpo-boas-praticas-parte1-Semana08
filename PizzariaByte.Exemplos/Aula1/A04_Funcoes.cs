// Aula 1. O código herdado, quebrado em métodos pequenos.
// Mesma entrada, mesmo resultado do A01_CodigoHerdado.
static class A04_Funcoes
{
    const decimal PrecoCalabresa = 45m;
    const decimal PrecoMargherita = 40m;
    const decimal PrecoRefri = 8m;
    const string CupomDezPorCento = "BYTE10";
    const decimal DescontoDoCupom = 0.10m;
    const decimal MinimoEntregaGratis = 100m;
    const int HoraDaTaxaNoturna = 22;
    const decimal TaxaNoturna = 12m;
    const decimal TaxaNormal = 7m;

    public static void Executar()
    {
        var itens = new List<string> { "calabresa", "calabresa", "refri" };
        decimal total = FecharPedido(itens, "BYTE10", true, 20);
        Console.WriteLine($"Total: R$ {total:0.00}");
    }

    // O método principal virou um resumo: 3 passos
    public static decimal FecharPedido(
        List<string> itens, string cupom,
        bool ehEntrega, int horaDoPedido)
    {
        decimal total = SomarItens(itens);
        total = AplicarCupom(total, cupom);
        if (ehEntrega)
            total += CalcularTaxaDeEntrega(
                total, horaDoPedido);
        return total;
    }

    static decimal SomarItens(List<string> itens)
    {
        decimal soma = 0;
        foreach (string item in itens)
            soma += BuscarPreco(item);
        return soma;
    }

    static decimal BuscarPreco(string item)
    {
        if (item == "calabresa") return PrecoCalabresa;
        if (item == "margherita") return PrecoMargherita;
        if (item == "refri") return PrecoRefri;
        return 0;
    }

    static decimal AplicarCupom(decimal valor,
        string cupom)
    {
        if (cupom == CupomDezPorCento)
            return valor * (1 - DescontoDoCupom);
        return valor;
    }

    static decimal CalcularTaxaDeEntrega(
        decimal valor, int horaDoPedido)
    {
        if (valor >= MinimoEntregaGratis)
            return 0;
        if (horaDoPedido >= HoraDaTaxaNoturna)
            return TaxaNoturna;
        return TaxaNormal;
    }
}
