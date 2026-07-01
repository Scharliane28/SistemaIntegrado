namespace SistemaIntegrado.Produtos
{
    internal class Produto
    {
        public int     Codigo     { get; set; }
        public string? Nome       { get; set; }
        public string? Categoria  { get; set; }
        public decimal Preco      { get; set; }
        public int     Quantidade { get; set; }
        public bool    Ativo      { get; set; }
    }
}
