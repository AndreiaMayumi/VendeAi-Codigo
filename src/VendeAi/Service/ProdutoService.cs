using System;
using System.Collections.Generic;
using VendeAi.Models;
using VendeAi.Api;
using VendeAi.Shared.DTOs;
using VendeAi.Repositories;
namespace VendeAi.Services;
public class ProdutoService
{
    public ProdutoService(ProdutoRepository repository, PedidoRepository? pedidoRepository = null) {}
    public string Cadastrar(Produto produto) => ApiClient.Executar<string>("api/produtos/cadastrar", new ProdutoCadastrarRequest(produto));
    public List<Produto> ListarProdutos() => ApiClient.Executar<List<Produto>>("api/produtos/listarprodutos", new { });
    public Produto? BuscarProdutoPorSku(string codigoSku) => ApiClient.Executar<Produto?>("api/produtos/buscarprodutoporsku", new ProdutoBuscarProdutoPorSkuRequest(codigoSku));
    public string AdicionarVariacao(string codigoSkuProduto, ProdutoVariacao variacao) => ApiClient.Executar<string>("api/produtos/adicionarvariacao", new ProdutoAdicionarVariacaoRequest(codigoSkuProduto, variacao));
    public string AtualizarProduto(Produto produto) => ApiClient.Executar<string>("api/produtos/atualizarproduto", new ProdutoAtualizarProdutoRequest(produto));
    public string AlterarStatusProduto(string codigoSku, StatusProduto status) => ApiClient.Executar<string>("api/produtos/alterarstatusproduto", new ProdutoAlterarStatusProdutoRequest(codigoSku, status));
    public string AlterarStatusVariacao(string codigoSkuProduto, int idVariacao, StatusProduto status) => ApiClient.Executar<string>("api/produtos/alterarstatusvariacao", new ProdutoAlterarStatusVariacaoRequest(codigoSkuProduto, idVariacao, status));
    public string AlterarStatusModalidade(string sku, int id, Modalidade modalidade, StatusProduto status) => ApiClient.Executar<string>("api/produtos/alterarstatusmodalidade", new ProdutoAlterarStatusModalidadeRequest(sku, id, modalidade, status));
    public string ExcluirModalidade(string sku, int id, Modalidade modalidade) => ApiClient.Executar<string>("api/produtos/excluirmodalidade", new ProdutoExcluirModalidadeRequest(sku, id, modalidade));
    public string ExcluirVariacao(string codigoSkuProduto, int idVariacao) => ApiClient.Executar<string>("api/produtos/excluirvariacao", new ProdutoExcluirVariacaoRequest(codigoSkuProduto, idVariacao));
    public string AdicionarModalidade(string sku, int id, ProdutoModalidade modalidade) => ApiClient.Executar<string>("api/produtos/adicionarmodalidade", new ProdutoAdicionarModalidadeRequest(sku, id, modalidade));
    public string EditarVariacao(string sku, int id, Modalidade modalidade, string cor, string tamanho, int quantidade, decimal preco, decimal? custo) => ApiClient.Executar<string>("api/produtos/editarvariacao", new ProdutoEditarVariacaoRequest(sku, id, modalidade, cor, tamanho, quantidade, preco, custo));
}
