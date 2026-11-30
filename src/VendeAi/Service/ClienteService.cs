using System;
using System.Collections.Generic;
using VendeAi.Models;
using VendeAi.Api;
using VendeAi.Shared.DTOs;
using VendeAi.Repositories;
namespace VendeAi.Service;
public class ClienteService
{
    public ClienteService(ClienteRepository repository) {}
    public void Cadastrar(Cliente cliente) => ApiClient.Executar<bool>("api/clientes/cadastrar", new ClienteCadastrarRequest(cliente));
    public List<Cliente> ListarTodos() => ApiClient.Executar<List<Cliente>>("api/clientes/listartodos", new { });
    public Cliente? BuscarPorCpf(string cpf) => ApiClient.Executar<Cliente?>("api/clientes/buscarporcpf", new ClienteBuscarPorCpfRequest(cpf));
    public void Atualizar(string cpfOriginal, Cliente clienteAtualizado) => ApiClient.Executar<bool>("api/clientes/atualizar", new ClienteAtualizarRequest(cpfOriginal, clienteAtualizado));
    public void Excluir(string cpf) => ApiClient.Executar<bool>("api/clientes/excluir", new ClienteExcluirRequest(cpf));
}
