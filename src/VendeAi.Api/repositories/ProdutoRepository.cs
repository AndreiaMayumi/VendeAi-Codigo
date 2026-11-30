using System;
using System.Collections.Generic;
using System.Linq;
using MySqlConnector;
using VendeAi.Api.Data;
using VendeAi.Models;

namespace VendeAi.Api.Repositories;

public class ProdutoRepository
{
    // Mantém as referências usadas pelas telas e pelos pedidos durante a sessão.
    private List<Produto>? produtos;
    private readonly Dictionary<Produto, int> ids = new();

    private static MySqlCommand Comando(MySqlConnection c, MySqlTransaction? t, string sql, params object?[] valores)
    {
        var cmd = new MySqlCommand(sql, c, t);
        for (int i = 0; i < valores.Length; i++)
            cmd.Parameters.AddWithValue("@p" + i, valores[i] ?? DBNull.Value);
        return cmd;
    }
    private static void Executar(MySqlConnection c, MySqlTransaction t, string sql, params object?[] valores)
    {
        using var cmd = Comando(c, t, sql, valores);
        cmd.ExecuteNonQuery();
    }
    private static int Inserir(MySqlConnection c, MySqlTransaction t, string sql, params object?[] valores)
    {
        using var cmd = Comando(c, t, sql, valores);
        cmd.ExecuteNonQuery();
        return checked((int)cmd.LastInsertedId);
    }
    private static void Gravar(Action<MySqlConnection, MySqlTransaction> acao)
    {
        try
        {
            using var c = ConexaoBanco.ObterConexao();
            c.Open();
            using var t = c.BeginTransaction();
            acao(c, t);
            t.Commit();
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException("Não foi possível gravar no banco: " + ex.Message, ex);
        }
    }
    private static string? Texto(MySqlDataReader r, string coluna) => r.IsDBNull(r.GetOrdinal(coluna)) ? null : r.GetString(coluna);
    private List<Produto> Carregar()
    {
        if (produtos != null) return produtos;
        using var c = ConexaoBanco.ObterConexao();
        c.Open();
        using var t = c.BeginTransaction();
        var mapa = new Dictionary<int, Produto>();
        var variacoes = new Dictionary<int, ProdutoVariacao>();
        using (var cmd = Comando(c, t, "SELECT * FROM produtos ORDER BY id_produto"))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
            {
                var p = new Produto { CodigoSku = r.GetString("codigo_sku"), Nome = r.GetString("nome"), Descricao = Texto(r,"descricao"), Categoria = Enum.Parse<Categoria>(r.GetString("categoria")), Marca = Texto(r,"marca"), Imagem = Texto(r,"imagem"), Status = Enum.Parse<StatusProduto>(r.GetString("status")) };
                mapa.Add(r.GetInt32("id_produto"), p);
            }
        using (var cmd = Comando(c, t, "SELECT * FROM produto_variacoes ORDER BY id_variacao"))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
            {
                var v = new ProdutoVariacao { Id = r.GetInt32("id_variacao"), CodigoSku = Texto(r,"codigo_sku"), Cor = Texto(r,"cor"), Tamanho = Texto(r,"tamanho"), Descricao = Texto(r,"descricao"), Imagem = Texto(r,"imagem"), Status = Enum.Parse<StatusProduto>(r.GetString("status")) };
                variacoes.Add(v.Id,v);
                mapa[r.GetInt32("id_produto")].Variacoes.Add(v);
            }
        using (var cmd = Comando(c, t, "SELECT * FROM produto_modalidades ORDER BY id_modalidade"))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
            {
                var m = new ProdutoModalidade { Id = r.GetInt32("id_modalidade"), Modalidade = Enum.Parse<Modalidade>(r.GetString("modalidade")), QuantidadeMinimaVenda = r.GetInt32("quantidade_minima_venda"), PrecoVenda = r.GetDecimal("preco_venda"), PrecoCusto = r.IsDBNull(r.GetOrdinal("preco_custo")) ? null : r.GetDecimal("preco_custo"), Status = Enum.Parse<StatusProduto>(r.GetString("status")) };
                if (r.IsDBNull(r.GetOrdinal("id_variacao"))) mapa[r.GetInt32("id_produto")].Modalidades.Add(m);
                else variacoes[r.GetInt32("id_variacao")].Modalidades.Add(m);
            }
        t.Commit();
        foreach (var par in mapa) ids.Add(par.Value, par.Key);
        return produtos = mapa.Values.ToList();
    }
    private static void InserirModalidade(MySqlConnection c, MySqlTransaction t, int p, int? v, ProdutoModalidade m)
    {
        m.Id = Inserir(c,t,"INSERT INTO produto_modalidades (id_produto,id_variacao,modalidade,quantidade_minima_venda,preco_venda,preco_custo,status) VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6)",p,v,m.Modalidade.ToString(),m.QuantidadeMinimaVenda,m.PrecoVenda,m.PrecoCusto,m.Status.ToString());
    }
    private static void InserirVariacao(MySqlConnection c, MySqlTransaction t, int p, ProdutoVariacao v)
    {
        v.Id = Inserir(c,t,"INSERT INTO produto_variacoes (id_produto,codigo_sku,cor,tamanho,descricao,imagem,status) VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6)",p,string.IsNullOrWhiteSpace(v.CodigoSku)?null:v.CodigoSku,v.Cor,v.Tamanho,v.Descricao,v.Imagem,v.Status.ToString());
        foreach(var m in v.Modalidades) InserirModalidade(c,t,p,v.Id,m);
    }
    public void Adicionar(Produto produto)
    {
        var lista = Carregar();
        int id = 0;
        Gravar((c,t) => {
            id = Inserir(c,t,"INSERT INTO produtos (codigo_sku,nome,descricao,categoria,marca,imagem,status) VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6)",produto.CodigoSku,produto.Nome,produto.Descricao,produto.Categoria.ToString(),produto.Marca,produto.Imagem,produto.Status.ToString());
            foreach(var m in produto.Modalidades) InserirModalidade(c,t,id,null,m);
            foreach(var v in produto.Variacoes) InserirVariacao(c,t,id,v);
        });
        ids.Add(produto,id); lista.Add(produto);
    }
    public List<Produto> ListarTodos() => Carregar();
    public bool ExisteSku(string sku) => Carregar().Any(p => string.Equals(p.CodigoSku,sku,StringComparison.OrdinalIgnoreCase) || p.Variacoes.Any(v => string.Equals(v.CodigoSku,sku,StringComparison.OrdinalIgnoreCase)));
    public Produto? BuscarPorSku(string sku) => Carregar().FirstOrDefault(p => string.Equals(p.CodigoSku,sku,StringComparison.OrdinalIgnoreCase));
    private Produto ObterProduto(string sku) => BuscarPorSku(sku) ?? throw new InvalidOperationException("Produto não encontrado.");
    public ProdutoVariacao ObterVariacao(string sku,int id) => ObterProduto(sku).Variacoes.FirstOrDefault(v=>v.Id==id) ?? throw new InvalidOperationException("Variação não encontrada.");
    public ProdutoModalidade ObterModalidade(string sku,int id,Modalidade modalidade) => ObterVariacao(sku,id).Modalidades.FirstOrDefault(m=>m.Modalidade==modalidade) ?? throw new InvalidOperationException("Modalidade não encontrada.");
    public void AdicionarVariacao(string codigoSkuProduto,ProdutoVariacao variacao)
    {
        var p=ObterProduto(codigoSkuProduto);
        if(p.Status==StatusProduto.Inativo) throw new InvalidOperationException("Produto inativo.");
        if(!string.IsNullOrWhiteSpace(variacao.CodigoSku)&&ExisteSku(variacao.CodigoSku)) throw new InvalidOperationException("Já existe um produto ou variação com este SKU.");
        Gravar((c,t)=>InserirVariacao(c,t,ids[p],variacao)); p.Variacoes.Add(variacao);
    }
    private static void Cascata(MySqlConnection c,MySqlTransaction t,int id,StatusProduto status)
    {
        Executar(c,t,"UPDATE produtos SET status=@p0 WHERE id_produto=@p1",status.ToString(),id);
        Executar(c,t,"UPDATE produto_variacoes SET status=@p0 WHERE id_produto=@p1",status.ToString(),id);
        Executar(c,t,"UPDATE produto_modalidades SET status=@p0 WHERE id_produto=@p1 AND id_variacao IS NOT NULL",status.ToString(),id);
    }
    private static void CascataMemoria(Produto p,StatusProduto status)
    {
        p.Status=status; foreach(var v in p.Variacoes){v.Status=status; foreach(var m in v.Modalidades)m.Status=status;}
    }
    public void Atualizar(Produto produtoAtualizado)
    {
        var p=ObterProduto(produtoAtualizado.CodigoSku);
        bool mudou=p.Status!=produtoAtualizado.Status;
        Gravar((c,t)=>{
            Executar(c,t,"UPDATE produtos SET nome=@p0,descricao=@p1,categoria=@p2,marca=@p3,imagem=@p4 WHERE id_produto=@p5",produtoAtualizado.Nome,produtoAtualizado.Descricao,produtoAtualizado.Categoria.ToString(),produtoAtualizado.Marca,produtoAtualizado.Imagem,ids[p]);
            if(mudou) Cascata(c,t,ids[p],produtoAtualizado.Status);
        });
        p.Nome=produtoAtualizado.Nome;p.Descricao=produtoAtualizado.Descricao;p.Categoria=produtoAtualizado.Categoria;p.Marca=produtoAtualizado.Marca;p.Imagem=produtoAtualizado.Imagem;
        if(mudou) CascataMemoria(p,produtoAtualizado.Status);
    }
    public void AlterarStatus(string codigoSku,StatusProduto status)
    {
        var p=ObterProduto(codigoSku); Gravar((c,t)=>Cascata(c,t,ids[p],status)); CascataMemoria(p,status);
    }
    public void AlterarStatusVariacao(string codigoSkuProduto,int idVariacao,StatusProduto status)
    {
        var p=ObterProduto(codigoSkuProduto);var v=ObterVariacao(codigoSkuProduto,idVariacao);
        if(status==StatusProduto.Ativo&&p.Status==StatusProduto.Inativo)throw new InvalidOperationException("Ative o produto antes de ativar uma variação.");
        Gravar((c,t)=>Executar(c,t,"UPDATE produto_variacoes SET status=@p0 WHERE id_variacao=@p1",status.ToString(),v.Id));v.Status=status;
    }
    public void AlterarStatusModalidade(string sku,int id,Modalidade modalidade,StatusProduto status)
    {
        var p=ObterProduto(sku);var v=ObterVariacao(sku,id);var m=ObterModalidade(sku,id,modalidade);
        if(status==StatusProduto.Ativo&&p.Status==StatusProduto.Inativo)throw new InvalidOperationException("Ative o produto primeiro.");
        Gravar((c,t)=>{Executar(c,t,"UPDATE produto_modalidades SET status=@p0 WHERE id_modalidade=@p1",status.ToString(),m.Id);if(status==StatusProduto.Ativo)Executar(c,t,"UPDATE produto_variacoes SET status='Ativo' WHERE id_variacao=@p0",v.Id);});
        m.Status=status;if(status==StatusProduto.Ativo)v.Status=status;
    }
    public void RemoverModalidade(string sku,int id,Modalidade modalidade)
    {
        var p=ObterProduto(sku);var v=ObterVariacao(sku,id);var m=ObterModalidade(sku,id,modalidade);bool ultima=v.Modalidades.Count==1;
        Gravar((c,t)=>{Executar(c,t,"DELETE FROM produto_modalidades WHERE id_modalidade=@p0",m.Id);if(ultima)Executar(c,t,"DELETE FROM produto_variacoes WHERE id_variacao=@p0",v.Id);});
        v.Modalidades.Remove(m);if(ultima)p.Variacoes.Remove(v);
    }
    public void RemoverVariacao(string codigoSkuProduto,int idVariacao)
    {
        var p=ObterProduto(codigoSkuProduto);var v=ObterVariacao(codigoSkuProduto,idVariacao);
        Gravar((c,t)=>{Executar(c,t,"DELETE FROM produto_modalidades WHERE id_variacao=@p0",v.Id);Executar(c,t,"DELETE FROM produto_variacoes WHERE id_variacao=@p0",v.Id);});p.Variacoes.Remove(v);
    }
    public void AdicionarModalidade(string sku,int id,ProdutoModalidade modalidade)
    {
        var p=ObterProduto(sku);var v=ObterVariacao(sku,id);Gravar((c,t)=>InserirModalidade(c,t,ids[p],v.Id,modalidade));v.Modalidades.Add(modalidade);
    }
    public void EditarVariacao(string sku,int id,Modalidade modalidade,string cor,string tamanho,int quantidade,decimal preco,decimal? custo)
    {
        var v=ObterVariacao(sku,id);var m=ObterModalidade(sku,id,modalidade);
        Gravar((c,t)=>{Executar(c,t,"UPDATE produto_variacoes SET cor=@p0,tamanho=@p1 WHERE id_variacao=@p2",cor,tamanho,v.Id);Executar(c,t,"UPDATE produto_modalidades SET quantidade_minima_venda=@p0,preco_venda=@p1,preco_custo=@p2 WHERE id_modalidade=@p3",quantidade,preco,custo,m.Id);});
        v.Cor=cor;v.Tamanho=tamanho;m.QuantidadeMinimaVenda=quantidade;m.PrecoVenda=preco;m.PrecoCusto=custo;
    }
}
