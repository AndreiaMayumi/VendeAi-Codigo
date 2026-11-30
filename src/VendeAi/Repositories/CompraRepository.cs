using System;
using System.Collections.Generic;
using VendeAi.Models;
using VendeAi.Api;
using VendeAi.Shared.DTOs;
using VendeAi.Repositories;
namespace VendeAi.Repositories;
public class CompraRepository
{
    public StatusCompra ObterStatus(string chave) => ApiClient.Executar<StatusCompra>("api/compras/obterstatus", new CompraObterStatusRequest(chave));
    public void SalvarStatus(string chave, StatusCompra status) => ApiClient.Executar<bool>("api/compras/salvarstatus", new CompraSalvarStatusRequest(chave, status));
}
