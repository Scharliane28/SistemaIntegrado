using System;

namespace SistemaIntegrado.Chamados
{
    internal static class ChamadoSeed
    {
        public static void PopularSeVazio(ChamadoDAO dao)
        {
            if (dao.Contar() > 0)
                return;

            // Registros de exemplo fornecidos no enunciado da Atividade 3
            var chamados = new[]
            {
                new Chamado { Cliente = "Laboratório 3", Equipamento = "Computador 05", Defeito = "Não liga, bipes intermitentes",     DataAbertura = new DateTime(2026, 6, 15), Status = "Aberto"         },
                new Chamado { Cliente = "Secretaria",     Equipamento = "Impressora HP", Defeito = "Ataolamento de papel constante",    DataAbertura = new DateTime(2026, 6, 18), Status = "Em Atendimento" },
                new Chamado { Cliente = "Sala de Aula 7", Equipamento = "Projetor Epson", Defeito = "Imagem com listras coloridas",     DataAbertura = new DateTime(2026, 6, 10), Status = "Resolvido"      },
            };

            foreach (var chamado in chamados)
                dao.Inserir(chamado);
        }
    }
}
