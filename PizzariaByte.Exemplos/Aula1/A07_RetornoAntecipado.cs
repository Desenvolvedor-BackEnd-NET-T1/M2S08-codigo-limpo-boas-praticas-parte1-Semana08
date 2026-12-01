// Aula 1. If dentro de if x retorno antecipado.
// Os dois métodos dão as mesmas respostas.
static class A07_RetornoAntecipado
{
    const int HoraDeFechar = 23;
    const decimal PedidoMinimo = 30m;

    public static void Executar()
    {
        Console.WriteLine(PodeEntregarAntes("Centro", 50, 23));
        Console.WriteLine(PodeEntregar("Centro", 50, 23));
        Console.WriteLine(PodeEntregarAntes("", 50, 20));
        Console.WriteLine(PodeEntregar("", 50, 20));
        Console.WriteLine(PodeEntregarAntes("Centro", 20, 20));
        Console.WriteLine(PodeEntregar("Centro", 20, 20));
        Console.WriteLine(PodeEntregarAntes("Centro", 50, 20));
        Console.WriteLine(PodeEntregar("Centro", 50, 20));
    }

    static string PodeEntregarAntes(string bairro,
        decimal total, int hora)
    {
        if (hora < HoraDeFechar)
        {
            if (bairro != "")
            {
                if (total >= PedidoMinimo)
                    return "Pode entregar";
                else
                    return "Pedido mínimo: R$ 30";
            }
            else
                return "Informe o bairro";
        }
        else
            return "Cozinha fechada";
    }

    static string PodeEntregar(string bairro,
        decimal total, int hora)
    {
        if (hora >= HoraDeFechar)
            return "Cozinha fechada";
        if (bairro == "")
            return "Informe o bairro";
        if (total < PedidoMinimo)
            return "Pedido mínimo: R$ 30";

        return "Pode entregar";
    }
}
