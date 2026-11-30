using MySqlConnector;
using VendeAi.Api.Data;

namespace VendeAi.Api.Repositories;

public class UsuarioRepository
{
    public async Task<UsuarioAutenticacao?> BuscarPorEmailAsync(string email)
    {
        using var conexao = ConexaoBanco.ObterConexao();

        await conexao.OpenAsync();

        const string sql = """
            SELECT id_usuario, nome, email, senha_hash, ativo
            FROM usuarios
            WHERE email = @email
            """;

        using var comando = new MySqlCommand(sql, conexao);

        comando.Parameters.AddWithValue("@email", email.Trim());

        using var leitor = await comando.ExecuteReaderAsync();

        if (!await leitor.ReadAsync())
            return null;

        return new UsuarioAutenticacao
        {
            Id = leitor.GetInt32("id_usuario"),
            Nome = leitor.GetString("nome"),
            Email = leitor.GetString("email"),
            SenhaHash = leitor.GetString("senha_hash"),
            Ativo = leitor.GetBoolean("ativo")
        };
    }
}

public class UsuarioAutenticacao
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string SenhaHash { get; set; } = string.Empty;

    public bool Ativo { get; set; }
}