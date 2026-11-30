using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using VendeAi.Shared.DTOs;

namespace VendeAi.Api;

public static class ApiClient
{
    private static readonly HttpClient client = new()
    {
        BaseAddress = new Uri((Environment.GetEnvironmentVariable("VENDEAI_API_URL") ?? "http://localhost:5086").TrimEnd('/') + "/"),
        Timeout = TimeSpan.FromSeconds(30)
    };

    public static async Task<LoginResponse?> LoginAsync(
        string email,
        string senha)
    {
        var request = new LoginRequest
        {
            Email = email,
            Senha = senha
        };

        using var resposta = await client.PostAsJsonAsync(
            "api/auth/login", request);

        if (resposta.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        resposta.EnsureSuccessStatusCode();

        return await resposta.Content
            .ReadFromJsonAsync<LoginResponse>();
    }
    public static T Executar<T>(string rota, object dados) => ExecutarAsync<T>(rota, dados).GetAwaiter().GetResult();
    private static async Task<T> ExecutarAsync<T>(string rota, object dados)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, rota);
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", SessaoUsuario.Token);
        req.Content = JsonContent.Create(dados);
        using var resposta = await client.SendAsync(req).ConfigureAwait(false);
        if (!resposta.IsSuccessStatusCode)
        {
            string mensagem = resposta.StatusCode == HttpStatusCode.Unauthorized ? "Sessão expirada. Entre novamente." : "Não foi possível concluir a operação.";
            try { var erro = await resposta.Content.ReadFromJsonAsync<Dictionary<string,string>>().ConfigureAwait(false); if (erro != null && erro.TryGetValue("mensagem", out var m)) mensagem = m; } catch (System.Text.Json.JsonException) { }
            throw new InvalidOperationException(mensagem);
        }
        return (await resposta.Content.ReadFromJsonAsync<T>().ConfigureAwait(false))!;
    }
}
