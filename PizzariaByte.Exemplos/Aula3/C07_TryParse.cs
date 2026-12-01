// Aula 3. Erro esperado (o usuário digita errado o tempo
// todo) não precisa de exceção: o TryParse responde
// "deu ou não deu" num bool.
static class C07_TryParse
{
    public static void Executar()
    {
        string[] digitados = { "2", "duas", "" };

        foreach (string digitado in digitados)
        {
            if (int.TryParse(digitado, out int quantidade))
                Console.WriteLine($"{quantidade} pizzas");
            else
                Console.WriteLine(
                    $"Quantidade inválida: '{digitado}'");
        }
    }
}
