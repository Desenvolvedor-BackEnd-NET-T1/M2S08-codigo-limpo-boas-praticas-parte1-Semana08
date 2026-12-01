// Aula 3. Código duplicado: a mesma regra escrita duas vezes.
static class C01_Duplicado
{
    public static void Executar()
    {
        var precos = new List<decimal> { 45, 45, 8 };
        Console.WriteLine("Antes:  balcão " +
            $"{TotalBalcaoAntes(precos, "BYTE10"):0.00} | " +
            $"delivery {TotalDeliveryAntes(precos, "BYTE10"):0.00}");
        Console.WriteLine("Depois: balcão " +
            $"{TotalBalcao(precos, "BYTE10"):0.00} | " +
            $"delivery {TotalDelivery(precos, "BYTE10"):0.00}");
    }

    // ---------------------------------- antes: duas cópias
    static decimal TotalBalcaoAntes(List<decimal> precos,
        string cupom)
    {
        decimal total = 0;
        foreach (decimal preco in precos)
            total += preco;
        if (cupom == "BYTE10")
            total -= total * 0.10m;
        return total;
    }

    static decimal TotalDeliveryAntes(List<decimal> precos,
        string cupom)
    {
        decimal total = 0;
        foreach (decimal preco in precos)
            total += preco;
        if (cupom == "BYTE10")
            total -= total * 0.15m;
        return total + 7;
    }

    // ---------------------------------- depois: um lugar só
    static decimal TotalBalcao(
        List<decimal> precos, string cupom)
    {
        decimal total = 0;
        foreach (decimal preco in precos)
            total += preco;
        return Cupom.Aplicar(total, cupom);
    }

    const decimal TaxaDeEntrega = 7m;

    static decimal TotalDelivery(
        List<decimal> precos, string cupom)
    {
        return TotalBalcao(precos, cupom)
            + TaxaDeEntrega;
    }
}
