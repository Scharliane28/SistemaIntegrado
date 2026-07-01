using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace SistemaIntegrado.Produtos
{
    public partial class FormProdutos : Form
    {
        private readonly ProdutoDAO _dao;
        private bool _atualizandoLista = false;

        public FormProdutos()
        {
            InitializeComponent();
            ConfigureVisualStyles();

            button1.Click  += Button1_Click;
            button2.Click  += Button2_Click;
            button3.Click  += Button3_Click;
            button4.Click  += Button4_Click;
            button5.Click  += Button5_Click;
            button6.Click  += Button6_Click;
            button7.Click  += Button7_Click;
            button8.Click  += Button8_Click;
            button9.Click  += Button9_Click;
            button10.Click += Button10_Click;

            listView1.SelectedIndexChanged += ListView1_SelectedIndexChanged;
            listView1.ItemCheck             += ListView1_ItemCheck;

            SetupListViewOwnerDraw();

            Load   += (_, _) => AjustarColunasListView();
            Resize += (_, _) => AjustarColunasListView();

            try
            {
                _dao = new ProdutoDAO();
                RefreshListView(_dao.ListarTodos());
            }
            catch (Exception ex)
            {
                _dao = null!;
                MostrarErroDb(ex, "conectar ao banco de dados");
            }
        }

        // ══════════════════════════ ListView Owner Draw ══════════════════════════

        private static readonly Color ColHeaderBg  = Color.FromArgb(22, 50, 85);
        private static readonly Color ColHeaderFg  = Color.White;
        private static readonly Color RowEven      = Color.White;
        private static readonly Color RowOdd       = Color.FromArgb(245, 248, 253);
        private static readonly Color RowSelected  = Color.FromArgb(210, 228, 255);
        private static readonly Color RowAlert     = Color.FromArgb(255, 244, 180); // fundo amarelo p/ estoque crítico
        private static readonly Color RowBorder    = Color.FromArgb(218, 226, 238);
        private static readonly Color TextNormal   = Color.FromArgb(40, 50, 65);
        private static readonly Color TextMuted    = Color.FromArgb(100, 115, 135);

        private const int ESTOQUE_CRITICO = 5;

        private void SetupListViewOwnerDraw()
        {
            listView1.DrawColumnHeader += ListView1_DrawColumnHeader;
            listView1.DrawItem         += ListView1_DrawItem;
            listView1.DrawSubItem      += ListView1_DrawSubItem;
        }

        private void ListView1_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
        {
            using var bg = new SolidBrush(ColHeaderBg);
            e.Graphics.FillRectangle(bg, e.Bounds);

            using var sep = new Pen(Color.FromArgb(48, 85, 130), 1);
            e.Graphics.DrawLine(sep,
                e.Bounds.Right - 1, e.Bounds.Top + 6,
                e.Bounds.Right - 1, e.Bounds.Bottom - 6);

            using var bot = new Pen(Color.FromArgb(12, 35, 65), 2);
            e.Graphics.DrawLine(bot,
                e.Bounds.Left, e.Bounds.Bottom - 1,
                e.Bounds.Right, e.Bounds.Bottom - 1);

            var textRect = new Rectangle(
                e.Bounds.X + 10, e.Bounds.Y,
                e.Bounds.Width - 20, e.Bounds.Height);

            TextRenderer.DrawText(e.Graphics, e.Header?.Text ?? string.Empty,
                new Font("Segoe UI", 9.5F, FontStyle.Bold),
                textRect, ColHeaderFg,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void ListView1_DrawItem(object? sender, DrawListViewItemEventArgs e) { }

        private void ListView1_DrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
        {
            if (e.Item == null || e.SubItem == null) return;

            bool alerta = e.Item.Tag is Produto p && p.Quantidade <= ESTOQUE_CRITICO;

            Color bg = e.Item.Selected
                ? RowSelected
                : alerta
                    ? RowAlert
                    : (e.ItemIndex % 2 == 0 ? RowEven : RowOdd);

            using var bgBrush = new SolidBrush(bg);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            using var borderPen = new Pen(RowBorder, 1);
            e.Graphics.DrawLine(borderPen,
                e.Bounds.Left, e.Bounds.Bottom - 1,
                e.Bounds.Right, e.Bounds.Bottom - 1);

            switch (e.ColumnIndex)
            {
                case 0: DrawCheckboxCell(e); break;
                case 3: DrawPrecoCell(e); break;
                case 4: DrawQuantidadeCell(e, alerta); break;
                case 5: DrawStatusCell(e); break;
                default:
                    DrawTextCell(e, e.SubItem.Text, TextNormal, new Font("Segoe UI", 10F));
                    break;
            }
        }

        private void DrawCheckboxCell(DrawListViewSubItemEventArgs e)
        {
            int cbSize = 15;
            int cbX    = e.Bounds.X + 8;
            int cbY    = e.Bounds.Y + (e.Bounds.Height - cbSize) / 2;

            CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(cbX, cbY),
                e.Item!.Checked ? CheckBoxState.CheckedNormal : CheckBoxState.UncheckedNormal);

            var textRect = new Rectangle(
                cbX + cbSize + 6, e.Bounds.Y,
                e.Bounds.Width - cbSize - 20, e.Bounds.Height);

            TextRenderer.DrawText(e.Graphics, e.SubItem!.Text,
                new Font("Segoe UI", 10F, FontStyle.Bold),
                textRect, TextNormal,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private static void DrawPrecoCell(DrawListViewSubItemEventArgs e)
        {
            var rect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.SubItem!.Text,
                new Font("Segoe UI", 10F, FontStyle.Bold),
                rect, Color.FromArgb(20, 90, 50),
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }

        private void DrawQuantidadeCell(DrawListViewSubItemEventArgs e, bool alerta)
        {
            string text = e.SubItem!.Text;

            if (!alerta)
            {
                DrawTextCell(e, text, TextNormal, new Font("Segoe UI", 10F));
                return;
            }

            string label = "⚠ " + text;
            int badgeH = 24;
            int badgeW = Math.Min(e.Bounds.Width - 14, 90);
            var badge  = new Rectangle(
                e.Bounds.X + 7,
                e.Bounds.Y + (e.Bounds.Height - badgeH) / 2,
                badgeW, badgeH);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(badge, 5);
            using var fill = new SolidBrush(Color.FromArgb(210, 140, 0));
            e.Graphics.FillPath(fill, path);
            e.Graphics.SmoothingMode = SmoothingMode.Default;

            TextRenderer.DrawText(e.Graphics, label,
                new Font("Segoe UI", 8.5F, FontStyle.Bold),
                badge, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private static void DrawStatusCell(DrawListViewSubItemEventArgs e)
        {
            string text  = e.SubItem!.Text;
            bool   ativo = string.Equals(text, "Ativo", StringComparison.OrdinalIgnoreCase);
            Color  fg    = ativo ? Color.FromArgb(27, 115, 45) : Color.FromArgb(150, 30, 30);
            string label = ativo ? "✔  Ativo" : "✖  Inativo";

            var rect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, label,
                new Font("Segoe UI", 10F, FontStyle.Bold),
                rect, fg,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private static void DrawTextCell(DrawListViewSubItemEventArgs e,
            string text, Color fg, Font font)
        {
            var rect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, text, font, rect, fg,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var gp = new GraphicsPath();
            gp.AddArc(r.X,                  r.Y,                   radius * 2, radius * 2, 180, 90);
            gp.AddArc(r.Right - radius * 2, r.Y,                   radius * 2, radius * 2, 270, 90);
            gp.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2,   0, 90);
            gp.AddArc(r.X,                  r.Bottom - radius * 2, radius * 2, radius * 2,  90, 90);
            gp.CloseFigure();
            return gp;
        }

        // ══════════════════════════ Button Events ══════════════════════════

        private void Button1_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Nome é obrigatório.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox4.Text.Trim(), out decimal preco) || preco < 0)
            {
                MessageBox.Show("Informe um preço válido (ex: 19.90).", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox6.Text.Trim(), out int quantidade) || quantidade < 0)
            {
                MessageBox.Show("Informe uma quantidade válida (inteiro >= 0).", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TryDb(() =>
            {
                int novoCodigo = _dao.Inserir(new Produto
                {
                    Nome       = textBox2.Text.Trim(),
                    Categoria  = textBox3.Text.Trim(),
                    Preco      = preco,
                    Quantidade = quantidade,
                    Ativo      = checkBox1.Checked
                });

                RefreshListView(_dao.ListarTodos());
                ClearInputFields();
                textBox1.Text = novoCodigo.ToString();
            });
        }

        private void Button2_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int codigo))
            {
                MessageBox.Show("Informe um código numérico para consultar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TryDb(() =>
            {
                var item = _dao.BuscarPorCodigo(codigo);
                if (item == null)
                    MessageBox.Show("Produto não encontrado.", "Resultado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    FillInputFields(item);
            });
        }

        private void Button3_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int codigo))
            {
                MessageBox.Show("Informe um código numérico para alterar.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox4.Text.Trim(), out decimal preco) || preco < 0)
            {
                MessageBox.Show("Informe um preço válido (ex: 19.90).", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox6.Text.Trim(), out int quantidade) || quantidade < 0)
            {
                MessageBox.Show("Informe uma quantidade válida (inteiro >= 0).", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TryDb(() =>
            {
                if (_dao.BuscarPorCodigo(codigo) == null)
                {
                    MessageBox.Show("Produto não encontrado.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _dao.Alterar(new Produto
                {
                    Codigo     = codigo,
                    Nome       = textBox2.Text.Trim(),
                    Categoria  = textBox3.Text.Trim(),
                    Preco      = preco,
                    Quantidade = quantidade,
                    Ativo      = checkBox1.Checked
                });

                RefreshListView(_dao.ListarTodos());
                ClearInputFields();
            });
        }

        private void Button4_Click(object? sender, EventArgs e)
        {
            int? codigoAlvo = null;

            if (listView1.SelectedItems.Count > 0 &&
                listView1.SelectedItems[0].Tag is Produto sel)
                codigoAlvo = sel.Codigo;
            else if (int.TryParse(textBox1.Text.Trim(), out int c))
                codigoAlvo = c;

            if (codigoAlvo == null)
            {
                MessageBox.Show("Selecione um item na lista ou informe o código para excluir.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TryDb(() =>
            {
                _dao.Excluir(codigoAlvo.Value);
                RefreshListView(_dao.ListarTodos());
                ClearInputFields();
            });
        }

        private void Button5_Click(object? sender, EventArgs e) =>
            TryDb(() => RefreshListView(_dao.ListarTodos()));

        private void Button6_Click(object? sender, EventArgs e) =>
            TryDb(() => RefreshListView(_dao.ListarEstoqueBaixo()));

        private void Button7_Click(object? sender, EventArgs e) =>
            TryDb(() => RefreshListView(_dao.ListarAtivos()));

        private void Button8_Click(object? sender, EventArgs e) =>
            TryDb(() => RefreshListView(_dao.ListarInativos()));

        private void Button9_Click(object? sender, EventArgs e)
        {
            var termo = textBox5.Text.Trim();
            if (string.IsNullOrEmpty(termo))
            {
                MessageBox.Show("Informe um termo para pesquisar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TryDb(() => RefreshListView(_dao.Pesquisar(termo)));
        }

        private void Button10_Click(object? sender, EventArgs e) =>
            TryDb(() => RefreshListView(_dao.ListarOrdenadosPorNome()));

        // ══════════════════════════ ListView Events ══════════════════════════

        private void ListView1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            if (listView1.SelectedItems[0].Tag is Produto item)
                FillInputFields(item);
        }

        private void ListView1_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (_atualizandoLista) return;

            var lvItem = listView1.Items[e.Index];
            if (lvItem.Tag is not Produto item) return;

            item.Ativo = e.NewValue == CheckState.Checked;

            TryDb(() => _dao.Alterar(item));

            lvItem.SubItems[5].Text = item.Ativo ? "Ativo" : "Inativo";
            listView1.Invalidate(lvItem.Bounds);
        }

        // ══════════════════════════ Helpers ══════════════════════════

        private void RefreshListView(IEnumerable<Produto> fonte)
        {
            var lista = fonte.ToList();
            _atualizandoLista = true;
            listView1.ItemCheck -= ListView1_ItemCheck;
            try
            {
                listView1.BeginUpdate();
                listView1.Items.Clear();
                foreach (var it in lista)
                {
                    var lvi = new ListViewItem(it.Codigo.ToString());
                    lvi.SubItems.Add(it.Nome      ?? string.Empty);
                    lvi.SubItems.Add(it.Categoria ?? string.Empty);
                    lvi.SubItems.Add(it.Preco.ToString("C"));
                    lvi.SubItems.Add(it.Quantidade.ToString());
                    lvi.SubItems.Add(it.Ativo ? "Ativo" : "Inativo");
                    lvi.Tag     = it;
                    lvi.Checked = it.Ativo;
                    listView1.Items.Add(lvi);
                }
            }
            finally
            {
                listView1.EndUpdate();
                listView1.ItemCheck += ListView1_ItemCheck;
                _atualizandoLista = false;
            }

            AjustarColunasListView();
        }

        private void AjustarColunasListView()
        {
            if (listView1.Columns.Count < 6) return;

            const int minNome = 120;
            int fixas = codigo.Width + categoria.Width + preco.Width + quantidade.Width + status.Width;

            bool temScroll = listView1.Items.Count > 0 &&
                listView1.GetItemRect(0).Height * listView1.Items.Count > listView1.ClientSize.Height;

            int scroll = temScroll ? SystemInformation.VerticalScrollBarWidth : 0;
            int livre  = listView1.ClientSize.Width - fixas - scroll - 4;

            nome.Width = Math.Max(minNome, livre);
        }

        private void FillInputFields(Produto item)
        {
            textBox1.Text     = item.Codigo.ToString();
            textBox2.Text     = item.Nome      ?? string.Empty;
            textBox3.Text     = item.Categoria ?? string.Empty;
            textBox4.Text     = item.Preco.ToString("0.00");
            textBox6.Text     = item.Quantidade.ToString();
            checkBox1.Checked = item.Ativo;
        }

        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox6.Clear();
            checkBox1.Checked = false;
        }

        /// <summary>
        /// Executa <paramref name="acao"/> e, em caso de exceção de banco,
        /// exibe uma mensagem amigável ao usuário.
        /// </summary>
        private void TryDb(Action acao)
        {
            try
            {
                acao();
            }
            catch (Exception ex)
            {
                MostrarErroDb(ex, "executar a operação");
            }
        }

        private static void MostrarErroDb(Exception ex, string contexto)
        {
            MessageBox.Show(
                $"Erro ao {contexto}:\n\n{ex.Message}\n\n" +
                "Verifique as configurações em Data\\DatabaseConfig.cs",
                "Erro de Banco de Dados",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
