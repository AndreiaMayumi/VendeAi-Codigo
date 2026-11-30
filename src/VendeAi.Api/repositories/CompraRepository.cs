
using System;
using MySqlConnector;
using VendeAi.Api.Data;
using VendeAi.Models;

namespace VendeAi.Api.Repositories;

public class CompraRepository
{
    public StatusCompra ObterStatus(string chave)
    {
        using var conexao = ConexaoBanco.ObterConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            SELECT status
            FROM compras_status
            WHERE chave = @chave";

        comando.Parameters.AddWithValue("@chave", chave);

        var resultado = comando.ExecuteScalar();

        if (resultado != null &&
            Enum.TryParse<StatusCompra>(
                resultado.ToString(), true, out var status))
        {
            return status;
        }

        return StatusCompra.Aberto;
    }

    public void SalvarStatus(string chave, StatusCompra status)
    {
        using var conexao = ConexaoBanco.ObterConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            INSERT INTO compras_status (chave, status)
            VALUES (@chave, @status)
            ON DUPLICATE KEY UPDATE status = @status";

        comando.Parameters.AddWithValue("@chave", chave);
        comando.Parameters.AddWithValue("@status", status.ToString());

        comando.ExecuteNonQuery();
    }
}
