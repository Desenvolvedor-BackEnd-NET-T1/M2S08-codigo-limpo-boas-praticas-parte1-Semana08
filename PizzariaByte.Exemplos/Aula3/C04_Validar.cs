// Aula 3. Valide na entrada: confira os dados no começo
// do método, antes de fazer qualquer coisa com eles.
static class C04_Validar
{
    public static void Executar()
    {
        var pizzas = new List<string>();
        AdicionarPizzas(pizzas, "calabresa", 2);
        Console.WriteLine($"{pizzas.Count} pizzas");
        AdicionarPizzas(pizzas, "margherita", 0);
    }

    static void AdicionarPizzas(List<string> pizzas,
        string sabor, int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantidade),
                "Precisa ser maior que zero.");

        for (int i = 0; i < quantidade; i++)
            pizzas.Add(sabor);
    }
}
