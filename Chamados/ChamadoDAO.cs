using MySql.Data.MySqlClient;
using SistemaIntegrado.Infra;

namespace SistemaIntegrado.Chamados
{
    /// <summary>
    /// Acesso a dados da tabela <c>ChamadosSuporte</c> no MySQL.
    /// Cria a tabela automaticamente se não existir.
    /// ATENÇÃO: a chave primária chama-se "id_chamado", não "codigo".
    /// </summary>
    internal class ChamadoDAO
    {
        public ChamadoDAO()
        {
            CriarTabelaSeNaoExistir();
            ChamadoSeed.PopularSeVazio(this);
        }

        private static void CriarTabelaSeNaoExistir()
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS ChamadosSuporte (
                    id_chamado    INT AUTO_INCREMENT PRIMARY KEY,
                    cliente       VARCHAR(150) NOT NULL,
                    equipamento   VARCHAR(100) NOT NULL,
                    defeito       TEXT         NOT NULL,
                    data_abertura DATE         NOT NULL,
                    status        VARCHAR(20)  DEFAULT 'Aberto'
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────── CRUD ────────────────────────────

        public int Inserir(Chamado item)
        {
            const string sql = @"
                INSERT INTO ChamadosSuporte (cliente, equipamento, defeito, data_abertura, status)
                VALUES (@cliente, @equipamento, @defeito, @data_abertura, @status)";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            BindParams(cmd, item);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public Chamado? BuscarPorId(int idChamado)
        {
            const string sql = "SELECT * FROM ChamadosSuporte WHERE id_chamado = @id LIMIT 1";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idChamado);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapRow(reader) : null;
        }

        public void Alterar(Chamado item)
        {
            const string sql = @"
                UPDATE ChamadosSuporte SET
                    cliente       = @cliente,
                    equipamento   = @equipamento,
                    defeito       = @defeito,
                    data_abertura = @data_abertura,
                    status        = @status
                WHERE id_chamado  = @id";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            BindParams(cmd, item);
            cmd.Parameters.AddWithValue("@id", item.IdChamado);
            cmd.ExecuteNonQuery();
        }

        public void AtualizarStatus(int idChamado, string novoStatus)
        {
            const string sql = "UPDATE ChamadosSuporte SET status = @status WHERE id_chamado = @id";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@status", novoStatus);
            cmd.Parameters.AddWithValue("@id", idChamado);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idChamado)
        {
            const string sql = "DELETE FROM ChamadosSuporte WHERE id_chamado = @id";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idChamado);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────── Queries ────────────────────────────

        public int Contar()
        {
            const string sql = "SELECT COUNT(*) FROM ChamadosSuporte";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<Chamado> ListarTodos() =>
            Listar("SELECT * FROM ChamadosSuporte ORDER BY data_abertura DESC, id_chamado DESC");

        public List<Chamado> ListarAbertos() =>
            Listar("SELECT * FROM ChamadosSuporte WHERE status = 'Aberto' ORDER BY data_abertura");

        public List<Chamado> ListarEmAtendimento() =>
            Listar("SELECT * FROM ChamadosSuporte WHERE status = 'Em Atendimento' ORDER BY data_abertura");

        public List<Chamado> ListarResolvidos() =>
            Listar("SELECT * FROM ChamadosSuporte WHERE status = 'Resolvido' ORDER BY data_abertura DESC");

        public List<Chamado> Pesquisar(string termo)
        {
            const string sql = @"
                SELECT * FROM ChamadosSuporte
                WHERE  cliente LIKE @termo
                    OR equipamento LIKE @termo
                    OR defeito LIKE @termo
                ORDER BY data_abertura DESC";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@termo", $"%{termo}%");
            return ReadAll(cmd);
        }

        // ──────────────────────────── Helpers ────────────────────────────

        private static List<Chamado> Listar(string sql)
        {
            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            return ReadAll(cmd);
        }

        private static List<Chamado> ReadAll(MySqlCommand cmd)
        {
            var list = new List<Chamado>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapRow(reader));
            return list;
        }

        private static Chamado MapRow(MySqlDataReader r) => new()
        {
            IdChamado    = r.GetInt32("id_chamado"),
            Cliente      = r.IsDBNull(r.GetOrdinal("cliente"))     ? null : r.GetString("cliente"),
            Equipamento  = r.IsDBNull(r.GetOrdinal("equipamento")) ? null : r.GetString("equipamento"),
            Defeito      = r.IsDBNull(r.GetOrdinal("defeito"))     ? null : r.GetString("defeito"),
            DataAbertura = r.GetDateTime("data_abertura"),
            Status       = r.IsDBNull(r.GetOrdinal("status")) ? "Aberto" : r.GetString("status"),
        };

        private static void BindParams(MySqlCommand cmd, Chamado item)
        {
            cmd.Parameters.AddWithValue("@cliente",       item.Cliente     ?? string.Empty);
            cmd.Parameters.AddWithValue("@equipamento",   item.Equipamento ?? string.Empty);
            cmd.Parameters.AddWithValue("@defeito",       item.Defeito     ?? string.Empty);
            cmd.Parameters.AddWithValue("@data_abertura", item.DataAbertura);
            cmd.Parameters.AddWithValue("@status",        item.Status);
        }
    }
}
