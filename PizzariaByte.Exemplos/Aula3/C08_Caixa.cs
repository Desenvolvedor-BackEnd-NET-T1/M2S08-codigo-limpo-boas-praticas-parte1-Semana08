// Aula 3. O código herdado da aula 1, limpo (Regras/Caixa.cs).
// Os mesmos pedidos do A01_CodigoHerdado.
static class C08_Caixa
{
    public static void Executar()
    {
        var itens = new List<string>
            { "calabresa", "calabresa", "refri" };
        var pedido = new Pedido(itens, "BYTE10",
            EhEntrega: true, Hora: 20);
        Console.WriteLine(Caixa.FecharPedido(pedido));

        var itens2 = new List<string>
            { "Calabresa", "calabresa", "refri" };
        var pedido2 = new Pedido(itens2, "BYTE10",
            EhEntrega: true, Hora: 20);
        Console.WriteLine(Caixa.FecharPedido(pedido2));
    }
}
