// Aula 3. try/catch onde dá para decidir o que fazer:
// aqui, na "tela" do atendente, que pode pedir de novo.
static class C05_TryCatch
{
    public static void Executar()
    {
        string[] digitados = { "calabresa", "Calabreza", "refri" };

        foreach (string item in digitados)
        {
            try
            {
                decimal preco = Cardapio.BuscarPreco(item);
                Console.WriteLine($"{item}: R$ {preco:0.00}");
            }
            catch (PedidoInvalidoException erro)
            {
                Console.WriteLine($"Ops: {erro.Message}. " +
                    "Digite de novo.");
            }
        }
    }
}
