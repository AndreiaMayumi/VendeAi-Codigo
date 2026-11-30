using VendeAi.Api.Repositories;
using VendeAi.Shared.DTOs;

namespace VendeAi.Api.Services;

public class AutenticacaoService
{
    private readonly UsuarioRepository _repository;
    private readonly TokenService _tokenService;

    public AutenticacaoService(
        UsuarioRepository repository,
        TokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse?> AutenticarAsync(
        LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Senha))
        {
            return null;
        }

        var usuario = await _repository.BuscarPorEmailAsync(
            request.Email);

        if (usuario == null || !usuario.Ativo)
            return null;

        bool senhaValida = BCrypt.Net.BCrypt.Verify(
            request.Senha,
            usuario.SenhaHash);

        if (!senhaValida)
            return null;

        return new LoginResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Token = _tokenService.GerarToken(usuario)
        };
    }
}