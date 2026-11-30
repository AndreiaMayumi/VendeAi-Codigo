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
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService service;
    public ClientesController(ClienteService service) { this.service = service;  }
    [HttpPost("cadastrar")]
    public IActionResult Cadastrar([FromBody] ClienteCadastrarRequest dados)
    {
        service.Cadastrar(dados.cliente);
        return Ok(true);
    }
    [HttpPost("listartodos")]
    public IActionResult ListarTodos()
    {
        return new JsonResult(service.ListarTodos());
    }
    [HttpPost("buscarporcpf")]
    public IActionResult BuscarPorCpf([FromBody] ClienteBuscarPorCpfRequest dados)
    {
        return new JsonResult(service.BuscarPorCpf(dados.cpf));
    }
    [HttpPost("atualizar")]
    public IActionResult Atualizar([FromBody] ClienteAtualizarRequest dados)
    {
        service.Atualizar(dados.cpfOriginal, dados.clienteAtualizado);
        return Ok(true);
    }
    [HttpPost("excluir")]
    public IActionResult Excluir([FromBody] ClienteExcluirRequest dados)
    {
        service.Excluir(dados.cpf);
        return Ok(true);
    }
}
