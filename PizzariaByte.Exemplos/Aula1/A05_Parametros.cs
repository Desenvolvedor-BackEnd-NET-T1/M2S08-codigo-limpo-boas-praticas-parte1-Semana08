// Aula 1. Muitos parâmetros: fácil de trocar a ordem sem perceber.
static class A05_Parametros
{
    public static void Executar()
    {
        // Antes: o que é true? E false? E o 2?
        Anotar("Ana", "calabresa", 2, true, false);
        // Os dois bool trocados: compila sem erro
        Anotar("Ana", "calabresa", 2, false, true);

        // Depois: o nome de cada argumento na chamada
        Anotar(cliente: "Ana", sabor: "calabresa",
            quantidade: 2,
            ehEntrega: true, estaPago: false);

        // Os dados andam juntos? Um record pode agrupar
        var pedido = new NovoPedido(
            Cliente: "Ana",
            Sabor: "calabresa",
            Quantidade: 2,
            EhEntrega: true,
            EstaPago: false);
        AnotarPedido(pedido);
    }

    static void Anotar(string cliente, string sabor,
        int quantidade, bool ehEntrega, bool estaPago)
    {
        Console.WriteLine($"{cliente}: {quantidade}x {sabor}, " +
            $"entrega={ehEntrega}, pago={estaPago}");
    }

    static void AnotarPedido(NovoPedido pedido)
    {
        Console.WriteLine($"{pedido.Cliente}: " +
            $"{pedido.Quantidade}x {pedido.Sabor}, " +
            $"entrega={pedido.EhEntrega}, pago={pedido.EstaPago}");
    }
}

// Os dados que andam juntos viram um record
record NovoPedido(string Cliente, string Sabor,
    int Quantidade, bool EhEntrega, bool EstaPago);
