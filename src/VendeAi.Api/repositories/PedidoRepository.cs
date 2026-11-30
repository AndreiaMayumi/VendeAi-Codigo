using System;
using System.Collections.Generic;
using System.Linq;
using MySqlConnector;
using VendeAi.Api.Data;
using VendeAi.Models;

namespace VendeAi.Api.Repositories;

public class PedidoRepository
{
    private readonly ClienteRepository clientesRepository;
    private readonly ProdutoRepository produtosRepository;
    public PedidoRepository(ClienteRepository clientesRepository, ProdutoRepository produtosRepository) { this.clientesRepository = clientesRepository; this.produtosRepository = produtosRepository; }
    private static MySqlCommand Cmd(MySqlConnection c, MySqlTransaction? t, string sql, params object?[] args)
    {
        var cmd = new MySqlCommand(sql,c,t);
        for(int i=0;i<args.Length;i++) cmd.Parameters.AddWithValue("@p"+i,args[i] ?? DBNull.Value);
        return cmd;
    }
    private static T Gravar<T>(Func<MySqlConnection,MySqlTransaction,T> acao)
    {
        try { using var c=ConexaoBanco.ObterConexao(); c.Open(); using var t=c.BeginTransaction(); var resultado=acao(c,t); t.Commit(); return resultado; }
        catch(MySqlException ex) { throw new InvalidOperationException("Não foi possível gravar o pedido: "+ex.Message,ex); }
    }
    private static int ClienteId(MySqlConnection c, MySqlTransaction t, Cliente cliente)
    {
        using var cmd=Cmd(c,t,"SELECT id_cliente FROM clientes WHERE cpf=@p0",cliente.CPF);
        return cmd.ExecuteScalar() is object id ? Convert.ToInt32(id) : throw new InvalidOperationException("Cliente não encontrado no banco.");
    }
    private static void InserirItens(MySqlConnection c,MySqlTransaction t,int codigo,Pedido pedido)
    {
        foreach(var item in pedido.Itens)
        {
            if(item.ProdutoModalidade.Id<=0) throw new InvalidOperationException("Modalidade sem identificação no banco.");
            using var cmd=Cmd(c,t,"INSERT INTO itens_pedido (codigo_pedido,id_modalidade,quantidade,preco_unitario) VALUES (@p0,@p1,@p2,@p3)",codigo,item.ProdutoModalidade.Id,item.Quantidade,item.PrecoUnitario);
            cmd.ExecuteNonQuery();
        }
    }
    public void Adicionar(Pedido pedido)
    {
        pedido.Codigo=Gravar((c,t)=>{
            using var cmd=Cmd(c,t,"INSERT INTO pedidos (id_cliente,data_pedido,data_prevista_entrega,status,forma_pagamento,observacoes,desconto) VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6)",ClienteId(c,t,pedido.Cliente),pedido.DataPedido,pedido.DataPrevistaEntrega,pedido.Status.ToString(),pedido.FormaPagamento?.ToString(),pedido.Observacoes,pedido.Desconto);
            cmd.ExecuteNonQuery(); int codigo=checked((int)cmd.LastInsertedId); InserirItens(c,t,codigo,pedido); return codigo;
        });
    }
    public List<Pedido> ListarTodos()
    {
        var clientes=clientesRepository.ListarTodos().ToDictionary(x=>x.CPF,StringComparer.OrdinalIgnoreCase);
        var modalidades=new Dictionary<int,(Produto P,ProdutoVariacao? V,ProdutoModalidade M)>();
        foreach(var p in produtosRepository.ListarTodos())
        {
            foreach(var m in p.Modalidades) modalidades.Add(m.Id,(p,null,m));
            foreach(var v in p.Variacoes) foreach(var m in v.Modalidades) modalidades.Add(m.Id,(p,v,m));
        }
        var pedidos=new Dictionary<int,Pedido>();
        using var c=ConexaoBanco.ObterConexao(); c.Open(); using var t=c.BeginTransaction();
        using(var cmd=Cmd(c,t,"SELECT p.*,c.cpf FROM pedidos p JOIN clientes c ON c.id_cliente=p.id_cliente ORDER BY p.codigo"))
        using(var r=cmd.ExecuteReader()) while(r.Read())
        {
            var p=new Pedido { Codigo=r.GetInt32("codigo"), Cliente=clientes[r.GetString("cpf")], DataPedido=r.GetDateTime("data_pedido"), DataPrevistaEntrega=r.IsDBNull(r.GetOrdinal("data_prevista_entrega"))?null:r.GetDateTime("data_prevista_entrega"), Status=Enum.Parse<StatusPedido>(r.GetString("status")), FormaPagamento=r.IsDBNull(r.GetOrdinal("forma_pagamento"))?null:Enum.Parse<FormaPagamento>(r.GetString("forma_pagamento")), Observacoes=r.IsDBNull(r.GetOrdinal("observacoes"))?string.Empty:r.GetString("observacoes"), Desconto=r.GetDecimal("desconto") };
            pedidos.Add(p.Codigo,p);
        }
        using(var cmd=Cmd(c,t,"SELECT * FROM itens_pedido ORDER BY id_item"))
        using(var r=cmd.ExecuteReader()) while(r.Read())
        {
            var m=modalidades[r.GetInt32("id_modalidade")];
            pedidos[r.GetInt32("codigo_pedido")].Itens.Add(new ItemPedido { Id=r.GetInt32("id_item"), Produto=m.P, ProdutoVariacao=m.V, ProdutoModalidade=m.M, Quantidade=r.GetInt32("quantidade"), PrecoUnitario=r.GetDecimal("preco_unitario") });
        }
        t.Commit(); return pedidos.Values.ToList();
    }
    public Pedido? BuscarPorCodigo(int codigo)=>ListarTodos().FirstOrDefault(p=>p.Codigo==codigo);
    public bool Atualizar(int codigo,Pedido pedidoAtualizado)=>Gravar((c,t)=>{
        var p=pedidoAtualizado;
        using var cmd=Cmd(c,t,"UPDATE pedidos SET id_cliente=@p0,data_pedido=@p1,data_prevista_entrega=@p2,status=@p3,forma_pagamento=@p4,observacoes=@p5,desconto=@p6 WHERE codigo=@p7",ClienteId(c,t,p.Cliente),p.DataPedido,p.DataPrevistaEntrega,p.Status.ToString(),p.FormaPagamento?.ToString(),p.Observacoes,p.Desconto,codigo);
        if(cmd.ExecuteNonQuery()==0) return false;
        using var del=Cmd(c,t,"DELETE FROM itens_pedido WHERE codigo_pedido=@p0",codigo); del.ExecuteNonQuery(); InserirItens(c,t,codigo,p); return true;
    });
    public bool Excluir(int codigo)=>Gravar((c,t)=>{ using var cmd=Cmd(c,t,"DELETE FROM pedidos WHERE codigo=@p0",codigo); return cmd.ExecuteNonQuery()>0; });
}
