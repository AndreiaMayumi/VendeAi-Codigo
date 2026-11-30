using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendeAi.Api.Services;
using VendeAi.Shared.DTOs;

namespace VendeAi.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AutenticacaoService _service;

    public AuthController(AutenticacaoService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
        var resultado = await _service.AutenticarAsync(request);

        if (resultado == null)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        return Ok(resultado);
    }

    [Authorize]
    [HttpGet("validar")]
    public IActionResult Validar()
    {
        return Ok(new
        {
            mensagem = "Token válido."
        });
    }
}