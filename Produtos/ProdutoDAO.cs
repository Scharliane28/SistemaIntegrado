using MySql.Data.MySqlClient;
using SistemaIntegrado.Infra;

namespace SistemaIntegrado.Produtos
{
    /// <summary>
    /// Acesso a dados da tabela <c>produtos</c> no MySQL.
    /// Cria a tabela automaticamente se não existir.
    /// </summary>
    internal class ProdutoDAO
    {
        // ──────────────────────────── Setup ────────────────────────────

        public ProdutoDAO()
        {
            CriarTabelaSeNaoExistir();
            ProdutoSeed.PopularSeVazio(this);
        }

        private static void CriarTabelaSeNaoExistir()
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS produtos (
                    codigo     INT            NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    nome       VARCHAR(255)   NOT NULL,
                    categoria  VARCHAR(100)   DEFAULT '',
                    preco      DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
                    quantidade INT            NOT NULL DEFAULT 0,
                    ativo      TINYINT(1)     NOT NULL DEFAULT 1
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────── CRUD ────────────────────────────

        public int Inserir(Produto item)
        {
            const string sql = @"
                INSERT INTO produtos (nome, categoria, preco, quantidade, ativo)
                VALUES (@nome, @categoria, @preco, @quantidade, @ativo)";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            BindParams(cmd, item);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public Produto? BuscarPorCodigo(int codigo)
        {
            const string sql = "SELECT * FROM produtos WHERE codigo = @codigo LIMIT 1";

            using var conn   = DatabaseConfig.GetConnection();
            using var cmd    = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapRow(reader) : null;
        }

        public bool ExisteCodigo(int codigo)
        {
            const string sql = "SELECT COUNT(*) FROM produtos WHERE codigo = @codigo";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public void Alterar(Produto item)
        {
            const string sql = @"
                UPDATE produtos
                SET    nome       = @nome,
                       categoria  = @categoria,
                       preco      = @preco,
                       quantidade = @quantidade,
                       ativo      = @ativo
                WHERE  codigo     = @codigo";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            BindParams(cmd, item);
            cmd.Parameters.AddWithValue("@codigo", item.Codigo);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int codigo)
        {
            const string sql = "DELETE FROM produtos WHERE codigo = @codigo";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────── Queries ────────────────────────────

        public int Contar()
        {
            const string sql = "SELECT COUNT(*) FROM produtos";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<Produto> ListarTodos() =>
            Listar("SELECT * FROM produtos ORDER BY codigo");

        public List<Produto> ListarEstoqueBaixo() =>
            Listar("SELECT * FROM produtos WHERE quantidade <= 5 ORDER BY codigo");

        public List<Produto> ListarAtivos() =>
            Listar("SELECT * FROM produtos WHERE ativo = 1 ORDER BY codigo");

        public List<Produto> ListarInativos() =>
            Listar("SELECT * FROM produtos WHERE ativo = 0 ORDER BY codigo");

        public List<Produto> Pesquisar(string termo)
        {
            const string sql = @"
                SELECT * FROM produtos
                WHERE  nome LIKE @termo
                    OR categoria LIKE @termo
                ORDER BY codigo";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@termo", $"%{termo}%");
            return ReadAll(cmd);
        }

        public List<Produto> ListarOrdenadosPorNome() =>
            Listar("SELECT * FROM produtos ORDER BY nome");

        // ──────────────────────────── Helpers ────────────────────────────

        private static List<Produto> Listar(string sql)
        {
            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            return ReadAll(cmd);
        }

        private static List<Produto> ReadAll(MySqlCommand cmd)
        {
            var list = new List<Produto>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapRow(reader));
            return list;
        }

        private static Produto MapRow(MySqlDataReader r) => new()
        {
            Codigo     = r.GetInt32("codigo"),
            Nome       = r.IsDBNull(r.GetOrdinal("nome"))      ? null : r.GetString("nome"),
            Categoria  = r.IsDBNull(r.GetOrdinal("categoria")) ? null : r.GetString("categoria"),
            Preco      = r.GetDecimal("preco"),
            Quantidade = r.GetInt32("quantidade"),
            Ativo      = r.GetBoolean("ativo"),
        };

        private static void BindParams(MySqlCommand cmd, Produto item)
        {
            cmd.Parameters.AddWithValue("@nome",       item.Nome      ?? string.Empty);
            cmd.Parameters.AddWithValue("@categoria",  item.Categoria ?? string.Empty);
            cmd.Parameters.AddWithValue("@preco",      item.Preco);
            cmd.Parameters.AddWithValue("@quantidade", item.Quantidade);
            cmd.Parameters.AddWithValue("@ativo",      item.Ativo ? 1 : 0);
        }
    }
}
