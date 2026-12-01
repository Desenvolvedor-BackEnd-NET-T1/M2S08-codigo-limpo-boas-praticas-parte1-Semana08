// Aula 2. Difícil de testar: a hora vem do relógio do
// computador e o resultado vai direto para a tela.
static class B04_TaxaDificil
{
    public static void Executar()
    {
        MostrarTaxa(80m);
    }

    static void MostrarTaxa(decimal subtotal)
    {
        int hora = DateTime.Now.Hour;
        decimal taxa = 7;
        if (subtotal >= 100)
            taxa = 0;
        else if (hora >= 22)
            taxa = 12;
        Console.WriteLine($"Taxa: R$ {taxa:0.00}");
    }
}
