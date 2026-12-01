using Microsoft.AspNetCore.Mvc;
using PizzariaByte.Regras;

namespace PizzariaByte.Api.Controllers;

// Aula 3. Erro de quem chamou (dado errado): 400 com a
// mensagem. Erro nosso (bug): 500, e ninguém vê detalhes.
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
        catch (ArgumentException erro)
        {
            return BadRequest(new { erro = erro.Message });
        }
        catch (InvalidOperationException erro)
        {
            return BadRequest(new { erro = erro.Message });
        }
    }
}
