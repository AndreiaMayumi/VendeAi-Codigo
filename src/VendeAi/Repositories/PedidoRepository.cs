using System;
using System.Collections.Generic;
using VendeAi.Models;
using VendeAi.Api;
using VendeAi.Shared.DTOs;
namespace VendeAi.Repositories;
public class PedidoRepository
{
    public List<Pedido> ListarTodos() => ApiClient.Executar<List<Pedido>>("api/pedidos/listartodos", new { });
    public Pedido? BuscarPorCodigo(int codigo) => ApiClient.Executar<Pedido?>("api/pedidos/buscarporcodigo", new PedidoBuscarPorCodigoRequest(codigo));
}
