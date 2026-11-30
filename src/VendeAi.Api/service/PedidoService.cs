
using System;
using System.Collections.Generic;
using System.Linq;
using VendeAi.Models;
using VendeAi.Api.Repositories;

namespace VendeAi.Api.Services;

public class PedidoService
{
    private readonly PedidoRepository pedidoRepository;
    private readonly ProdutoRepository produtos;
    private readonly ClienteRepository clientes;

    public PedidoService(PedidoRepository pedidoRepository, ProdutoRepository produtos, ClienteRepository clientes)
    {
        this.pedidoRepository = pedidoRepository; this.produtos = produtos; this.clientes = clientes;
    }

    // CADASTRAR PEDIDO
    public void Cadastrar(Pedido pedido)
    {
        Normalizar(pedido);
        ValidarPedido(pedido);
        pedidoRepository.Adicionar(pedido);
    }

    // LISTAR PEDIDOS
    public List<Pedido> ListarTodos()
    {
        return pedidoRepository.ListarTodos();
    }

    // BUSCAR PEDIDO PELO CÓDIGO
    public Pedido? BuscarPorCodigo(int codigo)
    {
        return pedidoRepository.BuscarPorCodigo(codigo);
    }

    // ATUALIZAR PEDIDO
    public void Atualizar(int codigo, Pedido pedidoAtualizado)
    {
        if (pedidoRepository.BuscarPorCodigo(codigo) == null)
        {
            throw new InvalidOperationException(
                "Pedido não encontrado."
            );
        }

        Normalizar(pedidoAtualizado);
        ValidarPedido(pedidoAtualizado);

        bool atualizado = pedidoRepository.Atualizar(
            codigo,
            pedidoAtualizado
        );

        if (!atualizado)
        {
            throw new InvalidOperationException(
                "Não foi possível atualizar o pedido."
            );
        }
    }

    // EXCLUIR PEDIDO
    public void Excluir(int codigo)
    {
        bool excluido = pedidoRepository.Excluir(codigo);

        if (!excluido)
        {
            throw new InvalidOperationException(
                "Pedido não encontrado."
            );
        }
    }

    private void Normalizar(Pedido pedido)
    {
        if (pedido?.Cliente == null || pedido.Itens == null) throw new ArgumentException("Pedido inválido.");
        pedido.Cliente = clientes.BuscarPorCpf(pedido.Cliente.CPF) ?? throw new ArgumentException("Cliente não encontrado.");
        foreach (var item in pedido.Itens)
        {
            if (item?.Produto == null || item.ProdutoModalidade == null) throw new ArgumentException("Item inválido.");
            var p = produtos.BuscarPorSku(item.Produto.CodigoSku) ?? throw new ArgumentException("Produto não encontrado.");
            var v = item.ProdutoVariacao == null ? null : p.Variacoes.FirstOrDefault(x => x.Id == item.ProdutoVariacao.Id) ?? throw new ArgumentException("Variação não encontrada.");
            var m = (v == null ? p.Modalidades : v.Modalidades).FirstOrDefault(x => x.Id == item.ProdutoModalidade.Id) ?? throw new ArgumentException("Modalidade não encontrada.");
            if (m.Status != StatusProduto.Ativo) throw new ArgumentException("Modalidade inativa.");
            item.Produto = p; item.ProdutoVariacao = v; item.ProdutoModalidade = m;
        }
    }

    // VALIDAÇÕES DO PEDIDO
    private void ValidarPedido(Pedido pedido)
    {
        if (pedido == null)
        {
            throw new ArgumentException(
                "Informe os dados do pedido."
            );
        }

        if (pedido.Cliente == null)
        {
            throw new ArgumentException(
                "Selecione um cliente para o pedido."
            );
        }

        if (pedido.Itens == null || pedido.Itens.Count == 0)
        {
            throw new ArgumentException(
                "Adicione pelo menos um produto ao pedido."
            );
        }

        if (!Enum.IsDefined(pedido.Status))
        {
            throw new ArgumentException(
                "Status do pedido inválido."
            );
        }

        if (pedido.FormaPagamento.HasValue &&
            !Enum.IsDefined(pedido.FormaPagamento.Value))
        {
            throw new ArgumentException(
                "Forma de pagamento inválida."
            );
        }

        if (pedido.DataPrevistaEntrega.HasValue &&
            pedido.DataPrevistaEntrega.Value.Date <
            pedido.DataPedido.Date)
        {
            throw new ArgumentException(
                "A data prevista de entrega não pode ser anterior à data do pedido."
            );
        }

        if (pedido.Observacoes?.Length > 500)
        {
            throw new ArgumentException(
                "As observações devem ter no máximo 500 caracteres."
            );
        }

        foreach (ItemPedido item in pedido.Itens)
        {
            ValidarItem(item);
        }

        if (pedido.Desconto < 0)
        {
            throw new ArgumentException(
                "O desconto não pode ser negativo."
            );
        }

        if (pedido.Desconto > pedido.Subtotal)
        {
            throw new ArgumentException(
                "O desconto não pode ser maior que o subtotal do pedido."
            );
        }
    }

    // VALIDAÇÕES DOS ITENS
    
    private void ValidarItem(ItemPedido item)
    {
        if (item == null)
        {
            throw new ArgumentException(
                "O pedido contém um item inválido.");
        }

        if (item.Produto == null)
        {
            throw new ArgumentException(
                "Selecione um produto válido.");
        }

        if (item.Produto.Status != StatusProduto.Ativo)
        {
            throw new ArgumentException(
                $"O produto '{item.Produto.Nome}' está inativo.");
        }

        if (item.ProdutoModalidade == null)
        {
            throw new ArgumentException(
                $"Selecione uma modalidade para '{item.Produto.Nome}'.");
        }

        List<ProdutoModalidade> modalidadesDisponiveis;

        if (item.ProdutoVariacao != null)
        {
            ProdutoVariacao variacao = item.ProdutoVariacao;

            bool pertenceAoProduto =
                item.Produto.Variacoes.Any(v =>
                    ReferenceEquals(v, variacao));

            if (!pertenceAoProduto)
            {
                throw new ArgumentException(
                    "A variação selecionada não pertence ao produto.");
            }

            if (variacao.Status != StatusProduto.Ativo)
            {
                throw new ArgumentException(
                    "A variação selecionada está inativa.");
            }

            modalidadesDisponiveis = variacao.Modalidades;
        }
        else
        {
            modalidadesDisponiveis = item.Produto.Modalidades;
        }

        bool modalidadeValida = modalidadesDisponiveis.Any(m =>
            ReferenceEquals(m, item.ProdutoModalidade));

        if (!modalidadeValida)
        {
            throw new ArgumentException(
                $"A modalidade selecionada não pertence à configuração escolhida de '{item.Produto.Nome}'.");
        }

        if (item.Quantidade <= 0)
        {
            throw new ArgumentException(
                "A quantidade deve ser maior que zero.");
        }

        int minimo = item.ProdutoModalidade.QuantidadeMinimaVenda;

        if (item.Quantidade < minimo)
        {
            throw new ArgumentException(
                $"A quantidade mínima para '{item.Produto.Nome}' " +
                $"na modalidade {item.ProdutoModalidade.Modalidade} " +
                $"é de {minimo} unidade(s).");
        }

        if (item.PrecoUnitario < 0)
        {
            throw new ArgumentException(
                "O preço unitário não pode ser negativo.");
        }
    }

}
