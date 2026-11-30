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
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService service;
    public PedidosController(PedidoService service) { this.service = service;  }
    [HttpPost("cadastrar")]
    public IActionResult Cadastrar([FromBody] PedidoCadastrarRequest dados)
    {
        service.Cadastrar(dados.pedido);
        return Ok(dados.pedido.Codigo);
    }
    [HttpPost("listartodos")]
    public IActionResult ListarTodos()
    {
        return new JsonResult(service.ListarTodos());
    }
    [HttpPost("buscarporcodigo")]
    public IActionResult BuscarPorCodigo([FromBody] PedidoBuscarPorCodigoRequest dados)
    {
        return new JsonResult(service.BuscarPorCodigo(dados.codigo));
    }
    [HttpPost("atualizar")]
    public IActionResult Atualizar([FromBody] PedidoAtualizarRequest dados)
    {
        service.Atualizar(dados.codigo, dados.pedidoAtualizado);
        return Ok(true);
    }
    [HttpPost("excluir")]
    public IActionResult Excluir([FromBody] PedidoExcluirRequest dados)
    {
        service.Excluir(dados.codigo);
        return Ok(true);
    }
}
