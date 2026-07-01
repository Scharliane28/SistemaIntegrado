using MySql.Data.MySqlClient;

namespace SistemaIntegrado.Infra
{
    /// <summary>
    /// Centraliza a string de conexão e fornece conexões prontas para uso.
    /// Compartilhada pelas 3 atividades (Produtos, Eventos e Chamados),
    /// que vivem no MESMO banco, cada uma em sua própria tabela.
    /// Edite os campos abaixo conforme o seu ambiente MySQL.
    /// </summary>
    internal static class DatabaseConfig
    {
        private const string Server   = "localhost";
        private const string Port     = "3306";
        private const string Database = "sistema_integrado";
        private const string User     = "root";
        private const string Password = "";

        public static string ConnectionString =>
            $"Server={Server};Port={Port};Database={Database};" +
            $"User={User};Password={Password};" +
            $"CharSet=utf8mb4;SslMode=Disabled;";

        /// <summary>
        /// Retorna uma <see cref="MySqlConnection"/> já aberta.
        /// O chamador é responsável por fazer Dispose (use <c>using</c>).
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Cria o banco "sistema_integrado" no servidor MySQL caso ainda não exista.
        /// Chamado uma única vez, na inicialização da aplicação (ver Program.cs).
        /// </summary>
        public static void EnsureDatabaseExists()
        {
            string connStringSemBanco =
                $"Server={Server};Port={Port};User={User};Password={Password};" +
                $"CharSet=utf8mb4;SslMode=Disabled;";

            using var conn = new MySqlConnection(connStringSemBanco);
            conn.Open();

            using var cmd = new MySqlCommand(
                $"CREATE DATABASE IF NOT EXISTS `{Database}` " +
                "CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;", conn);
            cmd.ExecuteNonQuery();
        }
    }
}
