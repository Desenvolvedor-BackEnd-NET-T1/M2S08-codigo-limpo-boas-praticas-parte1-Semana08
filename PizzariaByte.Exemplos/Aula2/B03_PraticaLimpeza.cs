// Aula 2. Prática: limpe os comentários e formate.
// O tempo médio das entregas da noite, em minutos.
//
// 1. Rode antes de mexer e anote a saída:
//    dotnet run -- pratica-limpeza
// 2. Formate o arquivo: Shift+Alt+F no VS Code.
// 3. Apague os comentários que só repetem o código,
//    o comentário que mente e o código comentado.
// 4. Dê nomes que dispensem comentário (t, Media, l, s, x).
// 5. Separe as ideias com uma linha em branco.
// 6. Rode de novo: a saída tem que ser a mesma.
static class B03_PraticaLimpeza
{
public static void Executar(){
    // lista de tempos
    var t=new List<int>{12,15,9,30};
  // chama o método e mostra
        Console.WriteLine(Media(t));}

// calcula a soma dos tempos
static double Media(List<int> l){
    // int maior = 0;
    // foreach (var x in l) if (x > maior) maior = x;
    // Console.WriteLine(maior);
    double s=0;
    // percorre a lista
    foreach(var x in l){s+=x;}
    // divide pelo total
    return s/l.Count;}
}
