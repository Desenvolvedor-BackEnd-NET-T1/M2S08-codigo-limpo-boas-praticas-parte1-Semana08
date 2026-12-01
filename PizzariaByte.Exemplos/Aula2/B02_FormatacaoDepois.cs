// Aula 2. Formatação: o mesmo código do B02_FormatacaoAntes.cs,
// arrumado pela ferramenta e depois separado em ideias.
static class B02_FormatacaoDepois
{
    public static void Executar()
    {
        var precos = new[] { 45m, 45m, 8m };

        decimal total = 0;
        foreach (decimal preco in precos)
            total += preco;

        if (total >= 100)
            Console.WriteLine("Grátis");
        else
            Console.WriteLine("Taxa: R$ 7");

        Console.WriteLine($"Total: {total}");
    }
}
