using crud.Models;
using crud.Services;
using Microsoft.AspNetCore.Mvc;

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
}