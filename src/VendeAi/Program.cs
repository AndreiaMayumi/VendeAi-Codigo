
using System;
using System.Windows.Forms;
using VendeAi.Data;
using MySqlConnector;

namespace VendeAi;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using var conexao = ConexaoBanco.ObterConexao();
            conexao.Open();
        }
        catch (InvalidOperationException)
        {
            MessageBox.Show(
                "A conexão com o banco de dados não foi configurada.\n\n" +
                "Entre em contato com o administrador do sistema.",
                "VendeAí | Configuração",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }
        catch (MySqlException)
        {
            MessageBox.Show(
                "Não foi possível conectar ao banco de dados.\n\n" +
                "Verifique a conexão com o servidor e tente novamente.",
                "VendeAí | Erro de conexão",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            return;
        }

        Application.Run(new Navegacao(new LoginForm()));
    }
}
