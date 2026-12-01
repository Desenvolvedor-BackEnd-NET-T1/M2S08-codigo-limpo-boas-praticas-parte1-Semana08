using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// Aula 3. Os testes que seguram a limpeza do Motoboy.cs.
// Não mude o que eles conferem: mude o Motoboy.cs.
public class MotoboyTestes
{
    [Fact]
    public void Entrega_de_ate_3_km_paga_5()
    {
        Assert.Equal(5m, Motoboy.Valor(3));
    }

    [Fact]
    public void Entrega_de_5_km_paga_8()
    {
        Assert.Equal(8m, Motoboy.Valor(5));
    }

    [Fact]
    public void Noite_com_chuva_paga_20_por_cento_a_mais()
    {
        var distancias = new List<int> { 2, 5 };

        decimal total = Motoboy.Pg(distancias, true);

        Assert.Equal(15.6m, total);
    }

    // Passo 5 da prática: apague o (Skip = "...") abaixo
    [Fact(Skip = "Aula 3: tire o Skip no passo 5")]
    public void Distancia_zero_lanca_excecao()
    {
        var distancias = new List<int> { 2, 0 };

        Assert.Throws<ArgumentException>(() =>
            Motoboy.Pg(distancias, false));
    }
}
