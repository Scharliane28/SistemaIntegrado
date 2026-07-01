namespace SistemaIntegrado.Produtos
{
    internal static class ProdutoSeed
    {
        public static void PopularSeVazio(ProdutoDAO dao)
        {
            if (dao.Contar() > 0)
                return;

            var produtos = new[]
            {
                new Produto { Nome = "Teclado Mecânico",      Categoria = "Periféricos", Preco = 259.90m, Quantidade = 12, Ativo = true  },
                new Produto { Nome = "Mouse Sem Fio",          Categoria = "Periféricos", Preco = 89.50m,  Quantidade = 3,  Ativo = true  },
                new Produto { Nome = "Monitor 24\"",           Categoria = "Monitores",   Preco = 749.00m, Quantidade = 7,  Ativo = true  },
                new Produto { Nome = "Headset Gamer",          Categoria = "Áudio",       Preco = 199.99m, Quantidade = 2,  Ativo = true  },
                new Produto { Nome = "Cabo HDMI 2m",           Categoria = "Acessórios",  Preco = 24.90m,  Quantidade = 50, Ativo = true  },
                new Produto { Nome = "Webcam Full HD",         Categoria = "Periféricos", Preco = 159.00m, Quantidade = 4,  Ativo = true  },
                new Produto { Nome = "SSD 480GB",              Categoria = "Armazenamento", Preco = 219.90m, Quantidade = 15, Ativo = true },
                new Produto { Nome = "Roteador Wi-Fi 6",       Categoria = "Redes",       Preco = 349.00m, Quantidade = 1,  Ativo = false },
                new Produto { Nome = "Suporte para Notebook",  Categoria = "Acessórios",  Preco = 79.90m,  Quantidade = 20, Ativo = true  },
                new Produto { Nome = "Carregador Universal",   Categoria = "Acessórios",  Preco = 49.90m,  Quantidade = 0,  Ativo = false },
            };

            foreach (var produto in produtos)
                dao.Inserir(produto);
        }
    }
}
