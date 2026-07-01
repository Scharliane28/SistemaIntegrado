using System;

namespace SistemaIntegrado.Eventos
{
    internal static class EventoSeed
    {
        public static void PopularSeVazio(EventoDAO dao)
        {
            if (dao.Contar() > 0)
                return;

            var agora = DateTime.Now;

            var eventos = new[]
            {
                new Evento { Titulo = "Reunião de Planejamento",   Local = "Sala 101",       DataHora = agora.Date.AddHours(9),            Prioridade = "Alta"  },
                new Evento { Titulo = "Apresentação do Projeto",   Local = "Auditório",      DataHora = agora.Date.AddHours(14),           Prioridade = "Alta"  },
                new Evento { Titulo = "Workshop de WinForms",      Local = "Lab 3",          DataHora = agora.AddDays(2).Date.AddHours(10),Prioridade = "Média" },
                new Evento { Titulo = "Retrospectiva da Sprint",   Local = "Sala 202",       DataHora = agora.AddDays(5).Date.AddHours(16),Prioridade = "Baixa" },
                new Evento { Titulo = "Treinamento de SQL",        Local = "Lab 1",          DataHora = agora.AddDays(-3).Date.AddHours(9),Prioridade = "Média" },
                new Evento { Titulo = "Entrevista de Estágio",     Local = "Sala RH",        DataHora = agora.AddDays(-1).Date.AddHours(11),Prioridade = "Alta" },
                new Evento { Titulo = "Manutenção do Servidor",    Local = "Datacenter",     DataHora = agora.AddDays(1).Date.AddHours(22),Prioridade = "Alta"  },
                new Evento { Titulo = "Confraternização da Equipe",Local = "Área Externa",   DataHora = agora.AddDays(10).Date.AddHours(18),Prioridade = "Baixa"},
            };

            foreach (var evento in eventos)
                dao.Inserir(evento);
        }
    }
}
