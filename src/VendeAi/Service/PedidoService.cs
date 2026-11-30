using System;
using System.Collections.Generic;
using VendeAi.Models;
using VendeAi.Api;
using VendeAi.Shared.DTOs;
using VendeAi.Repositories;
namespace VendeAi.Service;
public class PedidoService
{
    public PedidoService(PedidoRepository repository) {}
    public void Cadastrar(Pedido pedido) => pedido.Codigo = ApiClient.Executar<int>("api/pedidos/cadastrar", new PedidoCadastrarRequest(pedido));
    public List<Pedido> ListarTodos() => ApiClient.Executar<List<Pedido>>("api/pedidos/listartodos", new { });
    public Pedido? BuscarPorCodigo(int codigo) => ApiClient.Executar<Pedido?>("api/pedidos/buscarporcodigo", new PedidoBuscarPorCodigoRequest(codigo));
    public void Atualizar(int codigo, Pedido pedidoAtualizado) => ApiClient.Executar<bool>("api/pedidos/atualizar", new PedidoAtualizarRequest(codigo, pedidoAtualizado));
    public void Excluir(int codigo) => ApiClient.Executar<bool>("api/pedidos/excluir", new PedidoExcluirRequest(codigo));
}
