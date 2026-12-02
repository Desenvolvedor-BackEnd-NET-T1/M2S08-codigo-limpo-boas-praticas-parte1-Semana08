using Microsoft.AspNetCore.Mvc;
using PizzariaByte.Regras;

namespace PizzariaByte.Api.Controllers;

// Aula 3. Pedido que quebra uma regra do negócio: 400,
// com a mensagem (escrita para o cliente ler).
// Qualquer outra exceção é falha nossa: 500, sem detalhes.
[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    // POST api/pedidos/sem-tratamento
    // Antes: a exceção escapa e a API responde 500
    [HttpPost("sem-tratamento")]
    public IActionResult FecharSemTratamento(Pedido pedido)
    {
        decimal total = Caixa.FecharPedido(pedido);
        return Ok(new { total });
    }

    // POST api/pedidos
    [HttpPost]
    public IActionResult Fechar(Pedido pedido)
    {
        try
        {
            decimal total = Caixa.FecharPedido(pedido);
            return Ok(new { total });
        }
        catch (PedidoInvalidoException erro)
        {
            return BadRequest(new { erro = erro.Message });
        }
    }
}
