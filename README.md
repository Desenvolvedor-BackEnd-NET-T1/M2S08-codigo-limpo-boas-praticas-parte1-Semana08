# Pizzaria Byte, semana 08 (M2S08): projeto da turma

Código limpo: nomes e métodos, comentários, formatação, testes, código duplicado e
tratamento de erros. Requisitos: .NET 10 SDK.

```
dotnet build PizzariaByte.slnx
dotnet test PizzariaByte.slnx
```

| Projeto | O que é | Como rodar |
|---|---|---|
| `PizzariaByte.Exemplos` | Exemplos e exercícios das três aulas | `dotnet run -- <exemplo>` |
| `PizzariaByte.Regras` | As regras da pizzaria (cardápio, cupom, entrega, caixa, motoboy) | (usada pelos outros) |
| `PizzariaByte.Testes` | Os testes automatizados (xUnit) | `dotnet test` |
| `PizzariaByte.Api` | A Web API da aula 3 | `dotnet run` (http://localhost:5212/swagger) |

Rode os exemplos de dentro da pasta `PizzariaByte.Exemplos`. Sem nome
(`dotnet run`), o programa mostra a lista de exemplos.

## Exercícios

Os passos estão nos comentários de cada arquivo. Em todos, rode antes de mexer e
anote a saída: depois da limpeza, ela tem que ser a mesma.

| Aula | Exercício | Onde | Como testar |
|---|---|---|---|
| 1 | Nomes que se explicam | `PizzariaByte.Exemplos/Aula1/A08_PraticaNomes.cs` | `dotnet run -- pratica-nomes` |
| 1 | Quebre o método grande | `PizzariaByte.Exemplos/Aula1/A09_PraticaFuncoes.cs` | `dotnet run -- pratica-funcoes` |
| 2 | Limpe e formate | `PizzariaByte.Exemplos/Aula2/B03_PraticaLimpeza.cs` | `dotnet run -- pratica-limpeza` |
| 2 | Os testes do cupom | `PizzariaByte.Testes/CupomTestes.cs` | `dotnet test` |
| 3 | O pagamento do motoboy | `PizzariaByte.Regras/Motoboy.cs` | `dotnet test` (todo verde, sem teste pulado) |

Antes das práticas, `dotnet test` mostra 13 aprovados e 1 ignorado: o teste com
`Skip` é o do passo 5 da prática da aula 3.
