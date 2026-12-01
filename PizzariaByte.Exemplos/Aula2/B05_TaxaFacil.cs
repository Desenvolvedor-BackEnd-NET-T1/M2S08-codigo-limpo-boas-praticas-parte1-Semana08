// Aula 2. Fácil de testar: a regra (Entrega.CalcularTaxa,
// no projeto PizzariaByte.Regras) só faz a conta. Quem
// chama decide de onde vem a hora e onde mostrar.
static class B05_TaxaFacil
{
    public static void Executar()
    {
        int hora = DateTime.Now.Hour;
        decimal taxa = Entrega.CalcularTaxa(80m, hora);
        Console.WriteLine($"Agora: R$ {taxa:0.00}");

        // Qualquer hora, sem esperar o relógio
        Console.WriteLine(Entrega.CalcularTaxa(80m, 23));
        Console.WriteLine(Entrega.CalcularTaxa(80m, 19));
        Console.WriteLine(Entrega.CalcularTaxa(120m, 23));
    }
}
