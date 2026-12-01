namespace PizzariaByte.Regras;

// Aula 2. O cupom de desconto. É a regra testada na prática.
public static class Cupom
{
    public const string DezPorCento = "BYTE10";
    public const decimal Desconto = 0.10m;

    public static decimal Aplicar(decimal valor,
        string cupom)
    {
        if (cupom == DezPorCento)
            return valor * (1 - Desconto);
        return valor;
    }
}
