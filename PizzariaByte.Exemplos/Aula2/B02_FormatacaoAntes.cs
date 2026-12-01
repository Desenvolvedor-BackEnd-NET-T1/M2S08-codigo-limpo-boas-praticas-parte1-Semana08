// Aula 2. Formatação: este arquivo está bagunçado de propósito.
// Compila e roda igual ao B02_FormatacaoDepois.cs.
// Para arrumar: Shift+Alt+F no VS Code, ou dotnet format.
static class B02_FormatacaoAntes{
public static void Executar(){
var precos=new[]{45m,45m,8m};decimal total=0;
foreach(var preco in precos){total+=preco;}
  if(total>=100){Console.WriteLine("Grátis");}
        else{
Console.WriteLine("Taxa: R$ 7");}
  Console.WriteLine($"Total: {total}");}}
