namespace PizzariaByte.Regras;

// Aula 3. Os dados do pedido, juntos num record
// (no código herdado eram quatro parâmetros soltos: l, c, e, h).
public record Pedido(List<string> Itens, string Cupom,
    bool EhEntrega, int Hora);
