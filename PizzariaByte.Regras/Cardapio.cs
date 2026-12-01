namespace PizzariaByte.Regras;

// Aula 3. O cardápio. Quando o item não existe, avisa com
// uma exceção, em vez de cobrar zero e seguir em frente.
public static class Cardapio
{
    static readonly Dictionary<string, decimal> _precos = new()
    {
        ["calabresa"] = 45m,
        ["margherita"] = 40m,
        ["refri"] = 8m,
    };

    public static bool Existe(string item)
    {
        return _precos.ContainsKey(item.ToLower());
    }

    public static decimal BuscarPreco(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new ArgumentException(
                "Informe o item do pedido.");

        string nome = item.ToLower();
        if (!_precos.ContainsKey(nome))
            throw new ArgumentException(
                $"Item não existe no cardápio: {item}");

        return _precos[nome];
    }
}
