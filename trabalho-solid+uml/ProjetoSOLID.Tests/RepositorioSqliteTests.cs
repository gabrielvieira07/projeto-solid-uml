using ProjetoSOLID.dados;
using ProjetoSOLID.model;
using System;
using System.IO;
using Xunit;

namespace ProjetoSOLID.Tests
{
    public class RepositorioSqliteTests : IDisposable
    {
        private readonly string _dbPath;
        private readonly IConexaoFactory _factory;
        private readonly SqliteProdutoRepository _produtoRepo;
        private readonly SqliteCompraRepository _compraRepo;

        public RepositorioSqliteTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"teste_solid_{Guid.NewGuid():N}.db");
            _factory = new SqliteConexaoFactory($"Data Source={_dbPath}");
            new BancoInicializador(_factory).Inicializar();
            _produtoRepo = new SqliteProdutoRepository(_factory);
            _compraRepo = new SqliteCompraRepository(_factory);
        }

        [Fact]
        public void PersistenciaNN_DeveSalvarERecuperarCompraComMultiplosProdutos()
        {
            var p1 = new Produto(1, "Apostila", 35.00m, "Material didático");
            var p2 = new Produto(2, "Kit Canetas", 15.00m, "4 cores");
            _produtoRepo.Adicionar(p1);
            _produtoRepo.Adicionar(p2);

            var compra = new Compra(1, "João Pedro", new DateTime(2026, 12, 4, 14, 0, 0));
            compra.AdicionarItem(new ItemCompra(p1, 2));
            compra.AdicionarItem(new ItemCompra(p2, 1));
            _compraRepo.Adicionar(compra);

            var recuperada = _compraRepo.BuscarPorId(1);

            Assert.NotNull(recuperada);
            Assert.Equal("João Pedro", recuperada.Cliente);
            Assert.Equal(2, recuperada.Itens.Count);
            Assert.Equal(85.00m, recuperada.Total);
        }

        [Fact]
        public void IntegridadeReferencial_NaoDevePermitirExcluirProdutoVinculadoACompra()
        {
            var p1 = new Produto(1, "Calculadora", 45.00m);
            _produtoRepo.Adicionar(p1);

            var compra = new Compra(1, "Ana Clara", DateTime.Now);
            compra.AdicionarItem(new ItemCompra(p1, 1));
            _compraRepo.Adicionar(compra);

            Assert.Throws<InvalidOperationException>(() => _produtoRepo.Remover(1));
        }

        [Fact]
        public void ExcluirCompra_DeveRemoverItensEmCascataELiberarExclusaoDoProduto()
        {
            var p1 = new Produto(1, "Régua 30cm", 5.00m);
            _produtoRepo.Adicionar(p1);

            var compra = new Compra(1, "Lucas", DateTime.Now);
            compra.AdicionarItem(new ItemCompra(p1, 3));
            _compraRepo.Adicionar(compra);

            Assert.True(_compraRepo.Remover(1));
            Assert.Empty(_compraRepo.ListarTodos());
            Assert.True(_produtoRepo.Remover(1));
        }

        public void Dispose()
        {
            if (File.Exists(_dbPath))
            {
                try { File.Delete(_dbPath); } catch { }
            }
        }
    }
}
