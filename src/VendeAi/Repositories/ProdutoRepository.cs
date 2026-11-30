using System;
using System.Collections.Generic;
using VendeAi.Models;
using VendeAi.Api;
using VendeAi.Shared.DTOs;
namespace VendeAi.Repositories;
public class ProdutoRepository
{
    public List<Produto> ListarTodos() => ApiClient.Executar<List<Produto>>("api/produtos/listarprodutos", new { });
    public Produto? BuscarPorSku(string sku) => ApiClient.Executar<Produto?>("api/produtos/buscarprodutoporsku", new ProdutoBuscarProdutoPorSkuRequest(sku));
    public bool ExisteSku(string sku) => ApiClient.Executar<bool>("api/produtos/existesku", new ProdutoExisteSkuRequest(sku));
}
