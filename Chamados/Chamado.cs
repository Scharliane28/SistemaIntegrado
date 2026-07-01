using System;

namespace SistemaIntegrado.Chamados
{
    /// <summary>
    /// Mapeamento da tabela ChamadosSuporte:
    ///   id_chamado    INT           -> IdChamado (int)
    ///   cliente       VARCHAR(150)  -> Cliente (string)
    ///   equipamento   VARCHAR(100)  -> Equipamento (string)
    ///   defeito       TEXT          -> Defeito (string)
    ///   data_abertura DATE          -> DataAbertura (DateTime)
    ///   status        VARCHAR(20)   -> Status (string)
    /// </summary>
    internal class Chamado
    {
        public int      IdChamado    { get; set; }
        public string?  Cliente      { get; set; }
        public string?  Equipamento  { get; set; }
        public string?  Defeito      { get; set; }
        public DateTime DataAbertura { get; set; }
        public string   Status       { get; set; } = "Aberto";
    }
}
