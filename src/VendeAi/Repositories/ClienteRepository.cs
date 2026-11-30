using System;
using System.Collections.Generic;
using VendeAi.Models;
using VendeAi.Api;
using VendeAi.Shared.DTOs;
namespace VendeAi.Repositories;
public class ClienteRepository
{
    public List<Cliente> ListarTodos() => ApiClient.Executar<List<Cliente>>("api/clientes/listartodos", new { });
    public Cliente? BuscarPorCpf(string cpf) => ApiClient.Executar<Cliente?>("api/clientes/buscarporcpf", new ClienteBuscarPorCpfRequest(cpf));
}
