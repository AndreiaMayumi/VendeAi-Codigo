using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using VendeAi.Api.Repositories;
using VendeAi.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<AutenticacaoService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<ProdutoRepository>();
builder.Services.AddScoped<ProdutoService>();
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<PedidoRepository>();
builder.Services.AddScoped<CompraRepository>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<PedidoService>();

string chaveJwt = Environment.GetEnvironmentVariable(
    "VENDEAI_JWT_KEY")
    ?? throw new InvalidOperationException(
        "Chave JWT não configurada.");

if (Encoding.UTF8.GetByteCount(chaveJwt) < 32)
{
    throw new InvalidOperationException(
        "A chave JWT deve possuir pelo menos 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = "VendeAi.Api",
                ValidAudience = "VendeAi.Desktop",

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(chaveJwt)),

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.Use(async (context, next) =>
{
    try { await next(); }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or MySqlConnector.MySqlException)
    {
        if (context.Response.HasStarted) throw;
        app.Logger.LogWarning(ex, "Falha na operação");
        context.Response.StatusCode = 400;
        var mensagem = ex is MySqlConnector.MySqlException || ex.InnerException is MySqlConnector.MySqlException ? "Não foi possível gravar ou consultar o banco. Verifique os vínculos dos registros." : ex.Message;
        await context.Response.WriteAsJsonAsync(new { mensagem });
    }
});
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();