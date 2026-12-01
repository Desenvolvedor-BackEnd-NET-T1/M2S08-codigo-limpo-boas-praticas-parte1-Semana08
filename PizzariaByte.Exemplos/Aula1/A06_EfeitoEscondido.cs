// Aula 1. Efeito escondido: o nome promete uma coisa e o método faz duas.
static class A06_EfeitoEscondido
{
    public static void Executar()
    {
        Console.WriteLine("Antes:");
        Console.WriteLine(CupomEhValidoAntes("BYTE10"));
        Console.WriteLine(CupomEhValidoAntes("BYTE10"));

        _cuponsUsados.Clear();
        Console.WriteLine("Depois:");
        Console.WriteLine(CupomEhValido("BYTE10"));
        Console.WriteLine(CupomEhValido("BYTE10"));
        MarcarCupomComoUsado("BYTE10");
        Console.WriteLine(CupomEhValido("BYTE10"));
    }

    static readonly List<string> _cuponsUsados = new();

    // Antes: o nome diz "só confere"...
    static bool CupomEhValidoAntes(string cupom)
    {
        if (_cuponsUsados.Contains(cupom))
            return false;
        // ...mas aqui ele também gasta o cupom
        _cuponsUsados.Add(cupom);
        return cupom == "BYTE10";
    }

    // Depois: um método confere...
    static bool CupomEhValido(string cupom)
    {
        if (_cuponsUsados.Contains(cupom))
            return false;
        return cupom == "BYTE10";
    }

    // ...e outro, com nome claro, gasta o cupom
    static void MarcarCupomComoUsado(string cupom)
    {
        _cuponsUsados.Add(cupom);
    }
}
