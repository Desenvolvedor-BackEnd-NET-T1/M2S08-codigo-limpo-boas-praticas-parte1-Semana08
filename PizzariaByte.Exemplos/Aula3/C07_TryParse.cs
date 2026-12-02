// Aula 3. Erro esperado (o usuário digita errado o tempo
// todo) não precisa de exceção: o TryParse responde
// "deu ou não deu" num bool. Mas ele só diz se é um
// número: se a quantidade vale, quem decide é a regra.
static class C07_TryParse
{
    public static void Executar()
    {
        string[] digitados = { "2", "duas", "-2" };

        foreach (string digitado in digitados)
        {
            bool ehNumero = int.TryParse(digitado,
                out int quantidade);
            if (ehNumero && quantidade > 0)
                Console.WriteLine($"{quantidade} pizzas");
            else
                Console.WriteLine(
                    $"Quantidade inválida: '{digitado}'");
        }
    }
}
