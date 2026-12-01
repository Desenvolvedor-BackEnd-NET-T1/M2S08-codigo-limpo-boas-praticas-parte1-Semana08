// Aula 3. O erro escondido: o programa não reclama,
// mas o resultado está errado.
static class C02_ErroEscondido
{
    public static void Executar()
    {
        // O cliente digitou errado: "Calabreza"
        decimal preco = BuscarPreco("Calabreza");
        Console.WriteLine($"Preço: {preco}");

        // O cliente digitou a quantidade por extenso
        int quantidade = LerQuantidade("duas");
        Console.WriteLine($"Quantidade: {quantidade}");

        Console.WriteLine("Pedido enviado para a cozinha!");
    }

    // ---------------------------------- devolve um valor "mágico"
    static decimal BuscarPreco(string item)
    {
        if (item == "calabresa") return 45;
        if (item == "margherita") return 40;
        if (item == "refri") return 8;
        return 0;
    }

    // ---------------------------------- o catch vazio
    static int LerQuantidade(string digitado)
    {
        int quantidade = 0;
        try
        {
            quantidade = int.Parse(digitado);
        }
        catch
        {
        }
        return quantidade;
    }
}
