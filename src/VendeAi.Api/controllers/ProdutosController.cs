using System;
using System.Collections.Generic;
using VendeAi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using VendeAi.Api.Repositories;
using VendeAi.Api.Services;
using VendeAi.Shared.DTOs;
namespace VendeAi.Api.Controllers;
[ApiController, Authorize]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService service;
    public ProdutosController(ProdutoService service, ProdutoRepository repository) { this.service = service; this.repository = repository; }
    private readonly ProdutoRepository repository;
    [HttpGet]
    public IActionResult Listar() => Ok(service.ListarProdutos());
    [HttpGet("{sku}")]
    public IActionResult Buscar(string sku) { var produto = service.BuscarProdutoPorSku(sku); return produto == null ? NotFound() : Ok(produto); }
    [HttpPost("cadastrar")]
    public IActionResult Cadastrar([FromBody] ProdutoCadastrarRequest dados)
    {
        return new JsonResult(service.Cadastrar(dados.produto));
    }
    [HttpPost("listarprodutos")]
    public IActionResult ListarProdutos()
    {
        return new JsonResult(service.ListarProdutos());
    }
    [HttpPost("buscarprodutoporsku")]
    public IActionResult BuscarProdutoPorSku([FromBody] ProdutoBuscarProdutoPorSkuRequest dados)
    {
        return new JsonResult(service.BuscarProdutoPorSku(dados.codigoSku));
    }
    [HttpPost("adicionarvariacao")]
    public IActionResult AdicionarVariacao([FromBody] ProdutoAdicionarVariacaoRequest dados)
    {
        return new JsonResult(service.AdicionarVariacao(dados.codigoSkuProduto, dados.variacao));
    }
    [HttpPost("atualizarproduto")]
    public IActionResult AtualizarProduto([FromBody] ProdutoAtualizarProdutoRequest dados)
    {
        return new JsonResult(service.AtualizarProduto(dados.produto));
    }
    [HttpPost("alterarstatusproduto")]
    public IActionResult AlterarStatusProduto([FromBody] ProdutoAlterarStatusProdutoRequest dados)
    {
        return new JsonResult(service.AlterarStatusProduto(dados.codigoSku, dados.status));
    }
    [HttpPost("alterarstatusvariacao")]
    public IActionResult AlterarStatusVariacao([FromBody] ProdutoAlterarStatusVariacaoRequest dados)
    {
        return new JsonResult(service.AlterarStatusVariacao(dados.codigoSkuProduto, dados.idVariacao, dados.status));
    }
    [HttpPost("alterarstatusmodalidade")]
    public IActionResult AlterarStatusModalidade([FromBody] ProdutoAlterarStatusModalidadeRequest dados)
    {
        return new JsonResult(service.AlterarStatusModalidade(dados.sku, dados.id, dados.modalidade, dados.status));
    }
    [HttpPost("excluirmodalidade")]
    public IActionResult ExcluirModalidade([FromBody] ProdutoExcluirModalidadeRequest dados)
    {
        return new JsonResult(service.ExcluirModalidade(dados.sku, dados.id, dados.modalidade));
    }
    [HttpPost("excluirvariacao")]
    public IActionResult ExcluirVariacao([FromBody] ProdutoExcluirVariacaoRequest dados)
    {
        return new JsonResult(service.ExcluirVariacao(dados.codigoSkuProduto, dados.idVariacao));
    }
    [HttpPost("adicionarmodalidade")]
    public IActionResult AdicionarModalidade([FromBody] ProdutoAdicionarModalidadeRequest dados)
    {
        return new JsonResult(service.AdicionarModalidade(dados.sku, dados.id, dados.modalidade));
    }
    [HttpPost("editarvariacao")]
    public IActionResult EditarVariacao([FromBody] ProdutoEditarVariacaoRequest dados)
    {
        return new JsonResult(service.EditarVariacao(dados.sku, dados.id, dados.modalidade, dados.cor, dados.tamanho, dados.quantidade, dados.preco, dados.custo));
    }
    [HttpPost("existesku")]
    public IActionResult ExisteSku([FromBody] ProdutoExisteSkuRequest dados)
    {
        return new JsonResult(repository.ExisteSku(dados.sku));
    }
}
