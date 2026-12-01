// Aula 2. Comentários: os que atrapalham e os que ajudam.
static class B01_Comentarios
{
    const int LimitePedidoPequeno = 5;

    public static void Executar()
    {
        var itens = new List<string>
            { "calabresa", "calabresa", "margherita",
              "refri", "refri", "refri" };
        QueRepete(itens);
        NomeAntes(itens);
        NomeDepois(itens);
        Console.WriteLine(TaxaQueMente());
        Console.WriteLine(CalcularDesconto(100m));
        Console.WriteLine(ArredondarParaCartao(88.199m));
    }

    // ---------------------------------- o comentário repete o código
    static void QueRepete(List<string> itens)
    {
        // cria o total com zero
        decimal total = 0;
        // percorre os itens
        foreach (string item in itens)
            // soma 10 no total
            total += 10;
        // mostra o total
        Console.WriteLine(total);
    }

    // ---------------------------------- troque o comentário por um nome
    static void NomeAntes(List<string> itens)
    {
        // verifica se o pedido é grande
        if (itens.Count > 5)
            Console.WriteLine("Avisar a cozinha");
    }

    static void NomeDepois(List<string> itens)
    {
        if (EhPedidoGrande(itens))
            Console.WriteLine("Avisar a cozinha");
    }

    static bool EhPedidoGrande(List<string> itens)
    {
        return itens.Count > LimitePedidoPequeno;
    }

    // ---------------------------------- o comentário que mente
    static decimal TaxaQueMente()
    {
        // Taxa de entrega: R$ 5
        return 7m;
    }

    // ---------------------------------- código comentado
    static decimal CalcularDesconto(decimal valor)
    {
        // decimal desconto = valor * 0.05m;
        // if (valor > 200) desconto = 20;
        // return desconto;
        return valor * 0.10m;
    }

    // ---------------------------------- o comentário que explica o porquê
    static decimal ArredondarParaCartao(decimal valor)
    {
        // A maquininha recusa valores com mais de
        // duas casas decimais (ex.: 88,199). Por
        // isso arredondamos antes de cobrar.
        return Math.Round(valor, 2);
    }
}
