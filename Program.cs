using SistemaIntegrado.Infra;

namespace SistemaIntegrado
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Garante que o banco "sistema_integrado" exista antes de qualquer tela abrir.
                DatabaseConfig.EnsureDatabaseExists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Não foi possível conectar ao servidor MySQL:\n\n{ex.Message}\n\n" +
                    "Verifique se o MySQL está em execução e confira as credenciais em " +
                    "Infra\\DatabaseConfig.cs.",
                    "Erro de Conexão",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            Application.Run(new FormMenu());
        }
    }
}
