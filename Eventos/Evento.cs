using System;

namespace SistemaIntegrado.Eventos
{
    internal class Evento
    {
        public int      Codigo     { get; set; }
        public string?  Titulo     { get; set; }
        public string?  Local      { get; set; }
        public DateTime DataHora   { get; set; }
        public string?  Prioridade { get; set; } // Alta, Média, Baixa
    }
}
