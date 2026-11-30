using VendeAi.Shared.DTOs;

namespace VendeAi;

public static class SessaoUsuario
{
    public static int Id { get; private set; }

    public static string Nome { get; private set; } = "";

    public static string Email { get; private set; } = "";

    public static string Token { get; private set; } = "";

    public static bool Autenticado =>
        !string.IsNullOrWhiteSpace(Token);

    public static void Iniciar(LoginResponse usuario)
    {
        Id = usuario.Id;
        Nome = usuario.Nome;
        Email = usuario.Email;
        Token = usuario.Token;
    }

    public static void Encerrar()
    {
        Id = 0;
        Nome = "";
        Email = "";
        Token = "";
    }
}