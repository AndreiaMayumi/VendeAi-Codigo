using System;
using MySqlConnector;

namespace VendeAi.Api.Data;

public static class ConexaoBanco
{
    public static MySqlConnection ObterConexao()
    {
        string? senha = Environment.GetEnvironmentVariable(
            "VENDEAI_DB_PASSWORD");

        if (string.IsNullOrWhiteSpace(senha))
        {
            throw new InvalidOperationException(
                "A senha do banco de dados não foi configurada.");
        }

        string? certificado = Environment.GetEnvironmentVariable(
            "VENDEAI_DB_SSL_CA");

        var configuracao = new MySqlConnectionStringBuilder
        {
            Server = Environment.GetEnvironmentVariable(
                "VENDEAI_DB_HOST") ?? "localhost",

            Port = 3306,

            Database = "vendeai",

            UserID = Environment.GetEnvironmentVariable(
                "VENDEAI_DB_USER") ?? "vendeai_app",

            Password = senha
        };

        if (!string.IsNullOrWhiteSpace(certificado))
        {
            configuracao.SslMode = MySqlSslMode.VerifyFull;
            configuracao.SslCa = certificado;
        }

        return new MySqlConnection(
            configuracao.ConnectionString);
    }
}