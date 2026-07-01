using MySql.Data.MySqlClient;
using SistemaIntegrado.Infra;

namespace SistemaIntegrado.Eventos
{
    /// <summary>
    /// Acesso a dados da tabela <c>eventos</c> no MySQL.
    /// Cria a tabela automaticamente se não existir.
    /// </summary>
    internal class EventoDAO
    {
        public EventoDAO()
        {
            CriarTabelaSeNaoExistir();
            EventoSeed.PopularSeVazio(this);
        }

        private static void CriarTabelaSeNaoExistir()
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS eventos (
                    codigo     INT          NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    titulo     VARCHAR(255) NOT NULL,
                    local      VARCHAR(255) DEFAULT '',
                    data_hora  DATETIME     NOT NULL,
                    prioridade VARCHAR(50)  DEFAULT 'Média'
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────── CRUD ────────────────────────────

        public int Inserir(Evento item)
        {
            const string sql = @"
                INSERT INTO eventos (titulo, local, data_hora, prioridade)
                VALUES (@titulo, @local, @data_hora, @prioridade)";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            BindParams(cmd, item);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        public Evento? BuscarPorCodigo(int codigo)
        {
            const string sql = "SELECT * FROM eventos WHERE codigo = @codigo LIMIT 1";

            using var conn   = DatabaseConfig.GetConnection();
            using var cmd    = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapRow(reader) : null;
        }

        public bool ExisteCodigo(int codigo)
        {
            const string sql = "SELECT COUNT(*) FROM eventos WHERE codigo = @codigo";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public void Alterar(Evento item)
        {
            const string sql = @"
                UPDATE eventos
                SET    titulo     = @titulo,
                       local      = @local,
                       data_hora  = @data_hora,
                       prioridade = @prioridade
                WHERE  codigo     = @codigo";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            BindParams(cmd, item);
            cmd.Parameters.AddWithValue("@codigo", item.Codigo);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int codigo)
        {
            const string sql = "DELETE FROM eventos WHERE codigo = @codigo";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────── Queries ────────────────────────────

        public int Contar()
        {
            const string sql = "SELECT COUNT(*) FROM eventos";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<Evento> ListarTodos() =>
            Listar("SELECT * FROM eventos ORDER BY codigo");

        public List<Evento> ListarDeHoje() =>
            Listar("SELECT * FROM eventos WHERE DATE(data_hora) = CURDATE() ORDER BY data_hora");

        public List<Evento> ListarProximos() =>
            Listar("SELECT * FROM eventos WHERE data_hora >= NOW() ORDER BY data_hora");

        public List<Evento> ListarAltaPrioridade() =>
            Listar("SELECT * FROM eventos WHERE prioridade LIKE '%alta%' ORDER BY data_hora");

        public List<Evento> Pesquisar(string termo)
        {
            const string sql = @"
                SELECT * FROM eventos
                WHERE  titulo LIKE @termo
                    OR local  LIKE @termo
                ORDER BY data_hora";

            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@termo", $"%{termo}%");
            return ReadAll(cmd);
        }

        public List<Evento> ListarOrdenadosPorData() =>
            Listar("SELECT * FROM eventos ORDER BY data_hora");

        // ──────────────────────────── Helpers ────────────────────────────

        private static List<Evento> Listar(string sql)
        {
            using var conn = DatabaseConfig.GetConnection();
            using var cmd  = new MySqlCommand(sql, conn);
            return ReadAll(cmd);
        }

        private static List<Evento> ReadAll(MySqlCommand cmd)
        {
            var list = new List<Evento>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapRow(reader));
            return list;
        }

        private static Evento MapRow(MySqlDataReader r) => new()
        {
            Codigo     = r.GetInt32("codigo"),
            Titulo     = r.IsDBNull(r.GetOrdinal("titulo")) ? null : r.GetString("titulo"),
            Local      = r.IsDBNull(r.GetOrdinal("local"))  ? null : r.GetString("local"),
            DataHora   = r.GetDateTime("data_hora"),
            Prioridade = r.IsDBNull(r.GetOrdinal("prioridade")) ? null : r.GetString("prioridade"),
        };

        private static void BindParams(MySqlCommand cmd, Evento item)
        {
            cmd.Parameters.AddWithValue("@titulo",     item.Titulo ?? string.Empty);
            cmd.Parameters.AddWithValue("@local",      item.Local  ?? string.Empty);
            cmd.Parameters.AddWithValue("@data_hora",  item.DataHora);
            cmd.Parameters.AddWithValue("@prioridade", item.Prioridade ?? string.Empty);
        }
    }
}
