// Aula 1. Também dá para exagerar: extrair um método só
// vale quando o nome novo explica mais do que a conta.
static class A10_Exagero
{
    // Exagero: dois métodos para uma conta de uma linha
    static decimal CalcularTotalDoItem(
        decimal preco, int quantidade)
    {
        return Multiplicar(preco, quantidade);
    }

    static decimal Multiplicar(decimal a, decimal b)
    {
        return a * b;
    }

    // Na medida: a conta já se explica sozinha
    static void MostrarItem(decimal preco,
        int quantidade)
    {
        decimal totalDoItem = preco * quantidade;
        Console.WriteLine(totalDoItem);
    }
}
