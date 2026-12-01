// Escolha o exemplo pelo nome: dotnet run -- herdado
// Sem nome, mostra a lista.
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8; // acentos no terminal
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR"); // 95,20
CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

var exemplos = new Dictionary<string, Func<Task>>
{
    // Aula 1: nomes e funções
    ["herdado"] = Rodar(A01_CodigoHerdado.Executar),
    ["nomes"] = Rodar(A02_Nomes.Executar),
    ["convencoes"] = A03_Convencoes.Executar,
    ["funcoes"] = Rodar(A04_Funcoes.Executar),
    ["parametros"] = Rodar(A05_Parametros.Executar),
    ["efeito"] = Rodar(A06_EfeitoEscondido.Executar),
    ["retorno"] = Rodar(A07_RetornoAntecipado.Executar),
    ["pratica-nomes"] = Rodar(A08_PraticaNomes.Executar),
    ["pratica-funcoes"] = Rodar(A09_PraticaFuncoes.Executar),

    // Aula 2: comentários, formatação e testabilidade
    ["comentarios"] = Rodar(B01_Comentarios.Executar),
    ["formatacao-antes"] = Rodar(B02_FormatacaoAntes.Executar),
    ["formatacao-depois"] = Rodar(B02_FormatacaoDepois.Executar),
    ["pratica-limpeza"] = Rodar(B03_PraticaLimpeza.Executar),
    ["taxa-dificil"] = Rodar(B04_TaxaDificil.Executar),
    ["taxa-facil"] = Rodar(B05_TaxaFacil.Executar),

    // Aula 3: código duplicado e tratamento de erros
    ["duplicado"] = Rodar(C01_Duplicado.Executar),
    ["erro-escondido"] = Rodar(C02_ErroEscondido.Executar),
    ["throw"] = Rodar(C03_Throw.Executar),
    ["validar"] = Rodar(C04_Validar.Executar),
    ["try-catch"] = Rodar(C05_TryCatch.Executar),
    ["nao-engula"] = Rodar(C06_NaoEngula.Executar),
    ["try-parse"] = Rodar(C07_TryParse.Executar),
    ["caixa"] = Rodar(C08_Caixa.Executar),
};

if (args.Length == 0 || !exemplos.ContainsKey(args[0]))
{
    Console.WriteLine("Use: dotnet run -- <exemplo>");
    foreach (string nome in exemplos.Keys)
        Console.WriteLine("  " + nome);
    return;
}

await exemplos[args[0]]();

// Transforma um exemplo síncrono (void) em Task, para caber no dicionário
static Func<Task> Rodar(Action exemplo)
{
    return () =>
    {
        exemplo();
        return Task.CompletedTask;
    };
}
