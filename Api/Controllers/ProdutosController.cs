using crud.Models;
using crud.Services;
using Microsoft.AspNetCore.Mvc;
using Api.DTOs;
namespace Api.Controllers;

// Indica que esta classe é um Controller de API
[ApiController]

// Define a rota base como /produtos
[Route("produtos")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService produtoService;

    public ProdutosController(ProdutoService produtoService)
    {
        this.produtoService = produtoService;
    }

    // Busca os produtos no Service e retorna uma resposta HTTP 200 OK com os dados
    [HttpGet]
    public ActionResult<List<Produto>> Listar()
    {
        return Ok(produtoService.ListarProdutos());
    }

    [HttpPost]
    public ActionResult<Produto> Criar([FromBody] CriarProdutoDto dto)
    {
        if (dto.Preco is not decimal preco)
        {
            return BadRequest("O preço é obrigatório.");
        }

        Produto produto = produtoService.Criar(dto.Nome, preco);
        return StatusCode(201, produto);
    }
}