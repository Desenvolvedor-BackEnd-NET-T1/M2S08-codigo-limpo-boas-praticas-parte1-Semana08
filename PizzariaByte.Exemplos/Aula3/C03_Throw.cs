// Aula 3. throw: o método avisa que não consegue continuar.
// Ninguém trata a exceção aqui, então o programa para
// e mostra a mensagem (de propósito).
static class C03_Throw
{
    public static void Executar()
    {
        decimal preco = Cardapio.BuscarPreco("calabresa");
        Console.WriteLine($"calabresa: {preco}");

        preco = Cardapio.BuscarPreco("Calabreza");
        Console.WriteLine($"Calabreza: {preco}");

        Console.WriteLine("Pedido enviado para a cozinha!");
    }
}
