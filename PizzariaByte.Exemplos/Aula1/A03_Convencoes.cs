// Aula 1. O jeito de escrever nomes no C#.
// Não é regra do compilador: é o combinado de quem programa em C#.
static class A03_Convencoes
{
    public static async Task Executar()
    {
        var pedido = new PedidoDoBalcao();
        pedido.AdicionarPizza("calabresa");
        pedido.AdicionarPizza("margherita");
        await pedido.SalvarAsync();
        Console.WriteLine($"{pedido.Quantidade} pizzas");
    }
}

// Interface: I + PascalCase
interface IPedido
{
    void AdicionarPizza(string sabor);
}

// Classe: PascalCase
class PedidoDoBalcao : IPedido
{
    // Constante: PascalCase
    public const int LimiteDePizzas = 10;

    // Campo privado: _camelCase
    private List<string> _pizzas = new();

    // Propriedade: PascalCase
    public int Quantidade => _pizzas.Count;

    // Método: PascalCase
    // Parâmetro: camelCase
    public void AdicionarPizza(string sabor)
    {
        // Variável local: camelCase
        string saborMinusculo = sabor.ToLower();
        _pizzas.Add(saborMinusculo);
    }

    // Método assíncrono: termina em Async
    public async Task SalvarAsync()
    {
        await Task.Delay(100);
    }
}
