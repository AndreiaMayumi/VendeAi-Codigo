using System;
using MySqlConnector;

namespace VendeAi.Data;

public static class ConexaoBanco
{
    public static MySqlConnection ObterConexao()
    {
        string? senha = Environment.GetEnvironmentVariable(
            "VENDEAI_DB_PASSWORD"
        );

        if (string.IsNullOrWhiteSpace(senha))
        {
            throw new InvalidOperationException(
                "A senha do banco de dados não foi configurada."
            );
        }

        var configuracao = new MySqlConnectionStringBuilder
        {
            Server = "localhost",
            Port = 3306,
            Database = "vendeai",
            UserID = "vendeai_app",
            Password = senha
        };

        return new MySqlConnection(
            configuracao.ConnectionString
        );
    }
}