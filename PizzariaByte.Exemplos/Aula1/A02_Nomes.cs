// Aula 1. Nomes de variáveis: antes e depois.
// Cada par faz a mesma coisa. Só o "depois" se explica.
static class A02_Nomes
{
    public static void Executar()
    {
        IntencaoAntes();
        IntencaoDepois();
        AbreviacaoAntes();
        AbreviacaoDepois();
        Console.WriteLine(TaxaAntes(23) + " " + TaxaDepois(23));
        BooleanoAntes();
        BooleanoDepois();
        PluralAntes();
        PluralDepois();
    }

    // ---------------------------------- o nome revela a intenção
    static void IntencaoAntes()
    {
        int d = 35;
        int t = 2;
        Console.WriteLine(d);
        Console.WriteLine(t);
    }

    static void IntencaoDepois()
    {
        int minutosDeEspera = 35;
        int tentativaDeEntrega = 2;
        Console.WriteLine(minutosDeEspera);
        Console.WriteLine(tentativaDeEntrega);
    }

    // ---------------------------------- abreviações e nomes genéricos
    static void AbreviacaoAntes()
    {
        string nmCli = "Ana";
        decimal vlrTot = 95.20m;
        string dados = "Rua A, 10";
        Console.WriteLine($"{nmCli} {dados}");
        Console.WriteLine(vlrTot);
    }

    static void AbreviacaoDepois()
    {
        string nomeCliente = "Ana";
        decimal valorTotal = 95.20m;
        string enderecoEntrega = "Rua A, 10";
        Console.WriteLine(
            $"{nomeCliente} {enderecoEntrega}");
        Console.WriteLine(valorTotal);
    }

    // ---------------------------------- números mágicos
    static decimal TaxaAntes(int h)
    {
        if (h >= 22)
            return 12;
        return 7;
    }

    const int HoraDaTaxaNoturna = 22;
    const decimal TaxaNoturna = 12m;
    const decimal TaxaNormal = 7m;

    static decimal TaxaDepois(int horaDoPedido)
    {
        if (horaDoPedido >= HoraDaTaxaNoturna)
            return TaxaNoturna;
        return TaxaNormal;
    }

    // ---------------------------------- booleanos que parecem pergunta
    static void BooleanoAntes()
    {
        bool entrega = true;
        bool status = false;
        bool flag = true;
        if (entrega && !status && flag)
            Console.WriteLine("Cobrar na entrega");
    }

    static void BooleanoDepois()
    {
        bool ehEntrega = true;
        bool estaPago = false;
        bool aceitaCartao = true;
        if (ehEntrega && !estaPago && aceitaCartao)
            Console.WriteLine("Cobrar na entrega");
    }

    // ---------------------------------- lista no plural, item no singular
    static void PluralAntes()
    {
        var pizza = new List<string>
            { "calabresa", "margherita" };
        foreach (var p in pizza)
            Console.WriteLine(p);
    }

    static void PluralDepois()
    {
        var pizzas = new List<string>
            { "calabresa", "margherita" };
        foreach (string pizza in pizzas)
            Console.WriteLine(pizza);
    }
}
