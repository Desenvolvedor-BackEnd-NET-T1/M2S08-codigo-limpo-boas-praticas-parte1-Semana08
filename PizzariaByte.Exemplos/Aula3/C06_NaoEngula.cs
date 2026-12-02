// Aula 3. Não engula o erro: se este método não sabe
// resolver, ele registra o que aconteceu e passa o erro
// adiante com throw; (sem nada depois).
static class C06_NaoEngula
{
    public static void Executar()
    {
        var pedido = new Pedido(new List<string> { "Calabreza" },
            "", EhEntrega: false, Hora: 20);
        try
        {
            FecharComRegistro(pedido);
        }
        catch (PedidoInvalidoException erro)
        {
            Console.WriteLine($"Tela: {erro.Message}");
        }
    }

    static decimal FecharComRegistro(Pedido pedido)
    {
        try
        {
            return Caixa.FecharPedido(pedido);
        }
        catch (Exception erro)
        {
            Console.WriteLine($"[registro] {erro.Message}");
            throw;
        }
    }
}
