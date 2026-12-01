// Aula 1. Prática 2: quebre o método grande em métodos pequenos.
// A comanda que vai para a cozinha. A saída não pode mudar.
static class A09_PraticaFuncoes
{
    public static void Executar()
    {
        var itens = new List<string> { "calabresa", "refri", "margherita" };
        Comanda("Ana", itens, true);
    }

    // 1. Rode antes de mexer e anote a saída:
    //    dotnet run -- pratica-funcoes
    // 2. Dê nomes melhores (Comanda, i, min, e) e troque
    //    os números 15 e 20 por constantes.
    // 3. Crie um método para cada parte: o cabeçalho,
    //    os itens, o tempo de preparo e o rodapé.
    // 4. O método principal deve virar um resumo, com
    //    uma chamada por linha.
    // 5. Rode de novo: a saída tem que ser a mesma.
    static void Comanda(string c, List<string> l, bool e)
    {
        Console.WriteLine("====== PIZZARIA BYTE ======");
        Console.WriteLine("Cliente: " + c.ToUpper());
        foreach (var i in l)
            Console.WriteLine(" - " + i);
        int min = 0;
        foreach (var i in l)
        {
            if (i != "refri") min += 15;
        }
        if (e) min += 20;
        Console.WriteLine($"Pronto em: {min} min");
        Console.WriteLine("===========================");
    }
}
