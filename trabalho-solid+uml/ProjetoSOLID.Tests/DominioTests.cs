using ProjetoSOLID.model;
using System;
using Xunit;

namespace ProjetoSOLID.Tests
{
    public class DominioTests
    {
        [Fact]
        public void Produto_ComDadosValidos_DeveCriarComSucesso()
        {
            var produto = new Produto(1, "Caderno Universitário", 24.90m, "200 folhas");

            Assert.Equal(1, produto.Id);
            Assert.Equal("Caderno Universitário", produto.Nome);
            Assert.Equal(24.90m, produto.Preco);
            Assert.Equal("200 folhas", produto.Descricao);
        }

        [Theory]
        [InlineData(0, "Caneta", 2.50)]
        [InlineData(-1, "Caneta", 2.50)]
        [InlineData(1, "", 2.50)]
        [InlineData(1, "   ", 2.50)]
        [InlineData(1, "Caneta", -0.01)]
        public void Produto_ComDadosInvalidos_DeveLancarExcecao(int id, string nome, decimal preco)
        {
            Assert.Throws<ArgumentException>(() => new Produto(id, nome, preco));
        }

        [Fact]
        public void Compra_RelacionamentoNN_DeveSomarQuantidadesDeProdutoRepetidoECalcularTotal()
        {
            var p1 = new Produto(1, "Lápis", 2.00m);
            var p2 = new Produto(2, "Borracha", 3.50m);
            var compra = new Compra(1, "Maria Silva", DateTime.Now);

            compra.AdicionarItem(new ItemCompra(p1, 2));
            compra.AdicionarItem(new ItemCompra(p1, 3));
            compra.AdicionarItem(new ItemCompra(p2, 2));

            Assert.Equal(2, compra.Itens.Count);
            Assert.Equal(5, compra.Itens[0].Quantidade);
            Assert.Equal(17.00m, compra.Total);
        }

        [Fact]
        public void ItemCompra_DevePreservarPrecoHistoricoAposAlteracaoDoProduto()
        {
            var produto = new Produto(1, "Mochila", 120.00m);
            var item = new ItemCompra(produto, 1);

            produto.Atualizar("Mochila", 150.00m, "Reajuste");

            Assert.Equal(120.00m, item.PrecoUnitario);
            Assert.Equal(120.00m, item.Subtotal);
        }
    }
}
