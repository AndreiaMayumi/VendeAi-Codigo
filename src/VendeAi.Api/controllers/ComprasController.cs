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
[Route("api/compras")]
public class ComprasController : ControllerBase
{
    private readonly CompraRepository service;
    public ComprasController(CompraRepository service) { this.service = service;  }
    [HttpPost("obterstatus")]
    public IActionResult ObterStatus([FromBody] CompraObterStatusRequest dados)
    {
        return new JsonResult(service.ObterStatus(dados.chave));
    }
    [HttpPost("salvarstatus")]
    public IActionResult SalvarStatus([FromBody] CompraSalvarStatusRequest dados)
    {
        service.SalvarStatus(dados.chave, dados.status);
        return Ok(true);
    }
}
