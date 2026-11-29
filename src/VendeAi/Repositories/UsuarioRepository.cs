using MySqlConnector;
using VendeAi.Data;
using VendeAi.Models;

namespace VendeAi.Repositories;

public class UsuarioRepository
{
    public Usuario? BuscarPorEmail(string email)
    {
        using var c=ConexaoBanco.ObterConexao(); c.Open();
        using var cmd=new MySqlCommand("SELECT id_usuario,nome,email,senha_hash,ativo FROM usuarios WHERE email=@email",c);
        cmd.Parameters.AddWithValue("@email",email.Trim());
        using var r=cmd.ExecuteReader();
        return r.Read() ? new Usuario { Id=r.GetInt32("id_usuario"), Nome=r.GetString("nome"), Email=r.GetString("email"), SenhaHash=r.GetString("senha_hash"), Ativo=r.GetBoolean("ativo") } : null;
    }
}
