// Aula 1. O código herdado da Pizzaria Byte.
// Ele funciona e está em uso há anos. Mas o que ele faz?
static class A01_CodigoHerdado
{
    public static void Executar()
    {
        var l = new List<string>
            { "calabresa", "calabresa", "refri" };
        Console.WriteLine(Calc(l, "BYTE10", true, 20));

        // A mesma compra, com "Calabresa" maiúsculo
        var l2 = new List<string>
            { "Calabresa", "calabresa", "refri" };
        Console.WriteLine(Calc(l2, "BYTE10", true, 20));
    }

    public static decimal Calc(List<string> l,
        string c, bool e, int h)
    {
        decimal t = 0;
        foreach (var x in l)
        {
            if (x == "calabresa") t += 45;
            else if (x == "margherita") t += 40;
            else if (x == "refri") t += 8;
        }
        if (c == "BYTE10") t = t - t * 0.1m;
        if (e)
        {
            if (t < 100)
            {
                if (h >= 22) t += 12;
                else t += 7;
            }
        }
        return t;
    }
}
