namespace PizzariaByte.Regras;

// Aula 3. Prática final: limpe o pagamento do motoboy.
// R$ 5 por entrega de até 3 km, mais R$ 1,50 por km a mais.
// Noite com chuva: 20% a mais no total.
//
// 1. Rode os testes antes de mexer: dotnet test
//    (os do MotoboyTestes passam, um está pulado)
// 2. Renomeie com F2: Pg, Valor, km, k, chuva, t, v.
//    O F2 também troca os nomes no MotoboyTestes.cs.
// 3. Troque os números 5, 3, 1.5 e 0.2 por constantes.
// 4. A conta do km está duplicada: faça o Pg usar o
//    método Valor, em vez de repetir a regra.
// 5. Distância zero ou negativa hoje é ignorada sem
//    aviso. Lance uma ArgumentException com uma mensagem
//    clara. No MotoboyTestes.cs, apague o Skip do último
//    teste e rode de novo.
// 6. Pronto quando: dotnet test fica todo verde.
public static class Motoboy
{
    // pagamento do motoboy no fim da noite
    public static decimal Pg(List<int> km, bool chuva)
    {
        decimal t = 0;
        foreach (var k in km)
        {
            if (k <= 0) { }
            else if (k <= 3) t += 5;
            else t += 5 + (k - 3) * 1.5m;
        }
        // chuva
        if (chuva) t = t + t * 0.2m;
        return t;
    }

    // valor de uma entrega só (usado no aplicativo)
    public static decimal Valor(int k)
    {
        decimal v;
        if (k <= 3) v = 5;
        else v = 5 + (k - 3) * 1.5m;
        return v;
    }
}
