using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using VendeAi.Api.Repositories;

namespace VendeAi.Api.Services;

public class TokenService
{
    public string GerarToken(UsuarioAutenticacao usuario)
    {
        string chave = Environment.GetEnvironmentVariable(
            "VENDEAI_JWT_KEY")
            ?? throw new InvalidOperationException(
                "Chave JWT não configurada.");

        var claims = new[]
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                usuario.Id.ToString()),

            new Claim(
                JwtRegisteredClaimNames.Name,
                usuario.Nome),

            new Claim(
                JwtRegisteredClaimNames.Email,
                usuario.Email),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        var chaveSeguranca = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(chave));

        var credenciais = new SigningCredentials(
            chaveSeguranca,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "VendeAi.Api",
            audience: "VendeAi.Desktop",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}