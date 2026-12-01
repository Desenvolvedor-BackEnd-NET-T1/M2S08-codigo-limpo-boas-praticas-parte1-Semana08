// Aula 1. Prática 1: nomes que se explicam.
// Pontos do cartão fidelidade: 1 ponto a cada R$ 10,
// cliente VIP ganha o dobro e ninguém passa de 30 pontos.
static class A08_PraticaNomes
{
    public static void Executar()
    {
        Console.WriteLine(Pts(95.20m, true));
        Console.WriteLine(Pts(400m, false));
        Console.WriteLine(Pts(9.90m, true));
    }

    // 1. Rode antes de mexer e anote a saída:
    //    dotnet run -- pratica-nomes
    // 2. Renomeie o método, os parâmetros e as variáveis.
    //    Clique no nome e aperte F2: o VS Code troca em
    //    todos os lugares de uma vez.
    // 3. Troque os números 10, 2 e 30 por constantes
    //    com nome (const).
    // 4. Rode de novo: a saída tem que ser a mesma.
    static int Pts(decimal v, bool f)
    {
        int p = (int)(v / 10);
        if (f) p = p * 2;
        if (p > 30) p = 30;
        return p;
    }
}
