using System;
using System.Collections.Generic;
using System.Linq;
using MySqlConnector;
using VendeAi.Api.Data;
using VendeAi.Models;

namespace VendeAi.Api.Repositories;

public class ClienteRepository
{
    // Preserva as referências utilizadas pelos pedidos durante a sessão.
    private List<Cliente>? clientes;
    private readonly Dictionary<Cliente, int> ids = new();

    private static string Texto(MySqlDataReader r, string coluna) =>
        r.IsDBNull(r.GetOrdinal(coluna)) ? string.Empty : r.GetString(coluna);

    private List<Cliente> Carregar()
    {
        if (clientes != null) return clientes;
        var lista = new List<Cliente>();
        var mapa = new Dictionary<Cliente, int>();
        using var conexao = ConexaoBanco.ObterConexao();
        conexao.Open();
        using var cmd = new MySqlCommand("SELECT * FROM clientes ORDER BY id_cliente", conexao);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var cliente = new Cliente
            {
                Nome = Texto(r, "nome"),
                CPF = Texto(r, "cpf"),
                Email = Texto(r, "email"),
                Telefone = Texto(r, "telefone"),
                Endereco = Texto(r, "endereco"),
                Numero = Texto(r, "numero"),
                Complemento = Texto(r, "complemento"),
                Bairro = Texto(r, "bairro"),
                Cidade = Texto(r, "cidade"),
                Estado = Texto(r, "estado"),
                CEP = Texto(r, "cep"),
                Obs = Texto(r, "obs"),
                StatusCliente = Enum.Parse<StatusCliente>(r.GetString("status_cliente")),
                TipoCliente = Enum.Parse<TipoCliente>(r.GetString("tipo_cliente")),
            };
            lista.Add(cliente);
            mapa.Add(cliente, r.GetInt32("id_cliente"));
        }
        foreach (var par in mapa) ids.Add(par.Key, par.Value);
        clientes = lista;
        return lista;
    }

    private static void Parametros(MySqlCommand cmd, Cliente cliente)
    {
        cmd.Parameters.AddWithValue("@nome", cliente.Nome);
        cmd.Parameters.AddWithValue("@cpf", cliente.CPF);
        cmd.Parameters.AddWithValue("@email", cliente.Email);
        cmd.Parameters.AddWithValue("@telefone", cliente.Telefone);
        cmd.Parameters.AddWithValue("@endereco", cliente.Endereco);
        cmd.Parameters.AddWithValue("@numero", cliente.Numero);
        cmd.Parameters.AddWithValue("@complemento", cliente.Complemento);
        cmd.Parameters.AddWithValue("@bairro", cliente.Bairro);
        cmd.Parameters.AddWithValue("@cidade", cliente.Cidade);
        cmd.Parameters.AddWithValue("@estado", cliente.Estado);
        cmd.Parameters.AddWithValue("@cep", cliente.CEP);
        cmd.Parameters.AddWithValue("@obs", cliente.Obs);
        cmd.Parameters.AddWithValue("@status_cliente", cliente.StatusCliente.ToString());
        cmd.Parameters.AddWithValue("@tipo_cliente", cliente.TipoCliente.ToString());
    }

    private static T Gravar<T>(Func<MySqlConnection, T> acao)
    {
        try
        {
            using var conexao = ConexaoBanco.ObterConexao();
            conexao.Open();
            return acao(conexao);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Já existe um cliente cadastrado com esse CPF/CNPJ.", ex);
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            throw new InvalidOperationException("Este cliente está vinculado a pedidos. Inative-o em vez de excluir.", ex);
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            throw new InvalidOperationException(
                "Este cliente possui pedidos vinculados e não pode ser excluído. " +
                "Inative-o em vez de excluir.", ex);
        }
    }

    public void Adicionar(Cliente cliente)
    {
        var lista = Carregar();
        int id = Gravar(conexao =>
        {
            using var cmd = new MySqlCommand(
                "INSERT INTO clientes (nome, cpf, email, telefone, endereco, numero, complemento, bairro, cidade, estado, cep, obs, status_cliente, tipo_cliente) VALUES (@nome, @cpf, @email, @telefone, @endereco, @numero, @complemento, @bairro, @cidade, @estado, @cep, @obs, @status_cliente, @tipo_cliente)", conexao);
            Parametros(cmd, cliente);
            cmd.ExecuteNonQuery();
            return checked((int)cmd.LastInsertedId);
        });
        ids.Add(cliente, id);
        lista.Add(cliente);
    }

    public List<Cliente> ListarTodos() => new(Carregar());

    public Cliente? BuscarPorCpf(string cpf) =>
        Carregar().FirstOrDefault(cliente => cliente.CPF == cpf);

    public bool Atualizar(string cpf, Cliente clienteAtualizado)
    {
        var cliente = BuscarPorCpf(cpf);
        if (cliente == null) return false;
        int afetados = Gravar(conexao =>
        {
            using var cmd = new MySqlCommand(
                "UPDATE clientes SET nome = @nome, cpf = @cpf, email = @email, telefone = @telefone, endereco = @endereco, numero = @numero, complemento = @complemento, bairro = @bairro, cidade = @cidade, estado = @estado, cep = @cep, obs = @obs, status_cliente = @status_cliente, tipo_cliente = @tipo_cliente WHERE id_cliente = @id", conexao);
            Parametros(cmd, clienteAtualizado);
            cmd.Parameters.AddWithValue("@id", ids[cliente]);
            return cmd.ExecuteNonQuery();
        });
        if (afetados == 0) return false;
        cliente.Nome = clienteAtualizado.Nome;
        cliente.CPF = clienteAtualizado.CPF;
        cliente.Email = clienteAtualizado.Email;
        cliente.Telefone = clienteAtualizado.Telefone;
        cliente.Endereco = clienteAtualizado.Endereco;
        cliente.Numero = clienteAtualizado.Numero;
        cliente.Complemento = clienteAtualizado.Complemento;
        cliente.Bairro = clienteAtualizado.Bairro;
        cliente.Cidade = clienteAtualizado.Cidade;
        cliente.Estado = clienteAtualizado.Estado;
        cliente.CEP = clienteAtualizado.CEP;
        cliente.Obs = clienteAtualizado.Obs;
        cliente.StatusCliente = clienteAtualizado.StatusCliente;
        cliente.TipoCliente = clienteAtualizado.TipoCliente;
        return true;
    }

    public bool Excluir(string cpf)
    {
        var cliente = BuscarPorCpf(cpf);
        if (cliente == null) return false;
        int afetados = Gravar(conexao =>
        {
            using var cmd = new MySqlCommand("DELETE FROM clientes WHERE id_cliente = @id", conexao);
            cmd.Parameters.AddWithValue("@id", ids[cliente]);
            return cmd.ExecuteNonQuery();
        });
        if (afetados == 0) return false;
        ids.Remove(cliente);
        return Carregar().Remove(cliente);
    }
}
