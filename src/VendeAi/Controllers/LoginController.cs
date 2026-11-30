using VendeAi.Api;
using VendeAi.Shared.DTOs;

namespace VendeAi.Controllers;

public class LoginController
{
    public async Task<LoginResponse?> FazerLoginAsync(
        string email,
        string senha)
    {
        SessaoUsuario.Encerrar();

        var usuario = await ApiClient.LoginAsync(
            email, senha);

        if (usuario != null)
        {
            SessaoUsuario.Iniciar(usuario);
        }

        return usuario;
    }
}