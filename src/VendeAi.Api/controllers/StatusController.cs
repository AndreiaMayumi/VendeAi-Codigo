using Microsoft.AspNetCore.Mvc;
using VendeAi.Api.Data;

namespace VendeAi.Api.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> VerificarStatus()
    {
        try
        {
            using var conexao = ConexaoBanco.ObterConexao();

            await conexao.OpenAsync();

            return Ok(new
            {
                api = "Online",
                bancoDeDados = "Conectado"
            });
        }
        catch (Exception)
        {
            return StatusCode(503, new
            {
                api = "Online",
                bancoDeDados = "Indisponível"
            });
        }
    }
}