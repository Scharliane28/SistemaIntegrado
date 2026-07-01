using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SistemaIntegrado.Eventos
{
    public partial class FormEventos : Form
    {
        private readonly EventoDAO _dao;

        public FormEventos()
        {
            InitializeComponent();


            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
            button4.Click += Button4_Click;
            button5.Click += Button5_Click;
            button6.Click += Button6_Click;
            button7.Click += Button7_Click;
            button8.Click += Button8_Click;
            button9.Click += Button9_Click;
            button10.Click += Button10_Click;

            listView1.SelectedIndexChanged += ListView1_SelectedIndexChanged;

            SetupListViewOwnerDraw();

            Load += (_, _) => AjustarColunasListView();
            Resize += (_, _) => AjustarColunasListView();

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy HH:mm";
            dateTimePicker1.ShowUpDown = true;

            try
            {
                _dao = new EventoDAO();
                RefreshListView(_dao.ListarTodos());
            }
            catch (Exception ex)
            {
                _dao = null!;
                MostrarErroDb(ex, "conectar ao banco de dados");
            }
        }

        // ══════════════════════════ ListView Owner Draw ══════════════════════════

        private static readonly Color ColHeaderBg = Color.FromArgb(22, 50, 85);
        private static readonly Color ColHeaderFg = Color.White;
        private static readonly Color RowEven = Color.White;
        private static readonly Color RowOdd = Color.FromArgb(245, 248, 253);
        private static readonly Color RowSelected = Color.FromArgb(210, 228, 255);
        private static readonly Color RowPast = Color.FromArgb(236, 236, 236); // evento já ocorrido
        private static readonly Color RowBorder = Color.FromArgb(218, 226, 238);
        private static readonly Color TextNormal = Color.FromArgb(40, 50, 65);
        private static readonly Color TextMuted = Color.FromArgb(140, 140, 140);

        private void SetupListViewOwnerDraw()
        {
            listView1.DrawColumnHeader += ListView1_DrawColumnHeader;
            listView1.DrawItem += ListView1_DrawItem;
            listView1.DrawSubItem += ListView1_DrawSubItem;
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

            bool passado = e.Item.Tag is Evento ev && ev.DataHora < DateTime.Now;

            Color bg = e.Item.Selected
                ? RowSelected
                : passado
                    ? RowPast
                    : (e.ItemIndex % 2 == 0 ? RowEven : RowOdd);

            using var bgBrush = new SolidBrush(bg);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            using var borderPen = new Pen(RowBorder, 1);
            e.Graphics.DrawLine(borderPen,
                e.Bounds.Left, e.Bounds.Bottom - 1,
                e.Bounds.Right, e.Bounds.Bottom - 1);

            switch (e.ColumnIndex)
            {
                case 0: DrawCalendarCell(e, passado); break;
                case 4: DrawPriorityBadge(e, passado); break;
                default:
                    DrawTextCell(e, e.SubItem.Text,
                        passado ? TextMuted : TextNormal,
                        passado ? FontRiscado : FontNormal);
                    break;
            }
        }

        private static readonly Font FontNormal = new("Segoe UI", 10F);
        private static readonly Font FontRiscado = new("Segoe UI", 10F, FontStyle.Strikeout);

        private void DrawCalendarCell(DrawListViewSubItemEventArgs e, bool passado)
        {
            int iconSize = 18;
            int iconX = e.Bounds.X + 8;
            int iconY = e.Bounds.Y + (e.Bounds.Height - iconSize) / 2;
            var iconRect = new Rectangle(iconX, iconY, iconSize, iconSize);

            Color corIcone = passado ? Color.FromArgb(160, 160, 160) : Color.FromArgb(25, 100, 185);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var corpo = new Pen(corIcone, 1.5f))
            using (var topo = new SolidBrush(corIcone))
            {
                // corpo do calendário
                e.Graphics.DrawRectangle(corpo, iconRect);
                // barra superior (cabeçalho do calendário)
                e.Graphics.FillRectangle(topo, iconX, iconY, iconSize, 5);
                // "argolas"
                e.Graphics.FillRectangle(topo, iconX + 3, iconY - 2, 2, 4);
                e.Graphics.FillRectangle(topo, iconX + iconSize - 5, iconY - 2, 2, 4);
                // dia marcado
                e.Graphics.FillRectangle(topo, iconX + 6, iconY + 9, 4, 4);
            }
            e.Graphics.SmoothingMode = SmoothingMode.Default;

            var textRect = new Rectangle(
                iconX + iconSize + 6, e.Bounds.Y,
                e.Bounds.Width - iconSize - 20, e.Bounds.Height);

            TextRenderer.DrawText(e.Graphics, e.SubItem!.Text,
                passado ? FontRiscado : new Font("Segoe UI", 10F, FontStyle.Bold),
                textRect, passado ? TextMuted : TextNormal,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void DrawPriorityBadge(DrawListViewSubItemEventArgs e, bool passado)
        {
            string text = e.SubItem!.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                DrawTextCell(e, text, TextMuted, FontNormal);
                return;
            }

            Color badgeColor =
                text.IndexOf("alta", StringComparison.OrdinalIgnoreCase) >= 0 ? Color.FromArgb(183, 28, 28)
              : text.IndexOf("media", StringComparison.OrdinalIgnoreCase) >= 0 ||
                text.IndexOf("média", StringComparison.OrdinalIgnoreCase) >= 0 ? Color.FromArgb(220, 100, 0)
              : text.IndexOf("baixa", StringComparison.OrdinalIgnoreCase) >= 0 ? Color.FromArgb(30, 110, 50)
              : Color.FromArgb(90, 110, 130);

            if (passado) badgeColor = Color.FromArgb(170, 170, 170);

            int badgeH = 24;
            int badgeW = Math.Min(e.Bounds.Width - 14, 120);
            var badge = new Rectangle(
                e.Bounds.X + 7,
                e.Bounds.Y + (e.Bounds.Height - badgeH) / 2,
                badgeW, badgeH);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(badge, 5);
            using var fill = new SolidBrush(badgeColor);
            e.Graphics.FillPath(fill, path);
            e.Graphics.SmoothingMode = SmoothingMode.Default;

            TextRenderer.DrawText(e.Graphics, text,
                new Font("Segoe UI", 8.5F, FontStyle.Bold),
                badge, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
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
            gp.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            gp.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            gp.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            gp.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        // ══════════════════════════ Button Events ══════════════════════════

        private void Button1_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Título é obrigatório.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TryDb(() =>
            {
                int novoCodigo = _dao.Inserir(new Evento
                {
                    Titulo = textBox2.Text.Trim(),
                    Local = textBox3.Text.Trim(),
                    DataHora = dateTimePicker1.Value,
                    Prioridade = textBox4.Text.Trim()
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
                    MessageBox.Show("Evento não encontrado.", "Resultado",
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

            TryDb(() =>
            {
                if (_dao.BuscarPorCodigo(codigo) == null)
                {
                    MessageBox.Show("Evento não encontrado.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _dao.Alterar(new Evento
                {
                    Codigo = codigo,
                    Titulo = textBox2.Text.Trim(),
                    Local = textBox3.Text.Trim(),
                    DataHora = dateTimePicker1.Value,
                    Prioridade = textBox4.Text.Trim()
                });

                RefreshListView(_dao.ListarTodos());
                ClearInputFields();
            });
        }

        private void Button4_Click(object? sender, EventArgs e)
        {
            int? codigoAlvo = null;

            if (listView1.SelectedItems.Count > 0 &&
                listView1.SelectedItems[0].Tag is Evento sel)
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
            TryDb(() => RefreshListView(_dao.ListarDeHoje()));

        private void Button7_Click(object? sender, EventArgs e) =>
            TryDb(() => RefreshListView(_dao.ListarProximos()));

        private void Button8_Click(object? sender, EventArgs e) =>
            TryDb(() => RefreshListView(_dao.ListarAltaPrioridade()));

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
            TryDb(() => RefreshListView(_dao.ListarOrdenadosPorData()));

        // ══════════════════════════ ListView Events ══════════════════════════

        private void ListView1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            if (listView1.SelectedItems[0].Tag is Evento item)
                FillInputFields(item);
        }

        // ══════════════════════════ Helpers ══════════════════════════

        private void RefreshListView(IEnumerable<Evento> fonte)
        {
            var lista = fonte.ToList();
            listView1.BeginUpdate();
            listView1.Items.Clear();
            foreach (var it in lista)
            {
                var lvi = new ListViewItem(it.Codigo.ToString());
                lvi.SubItems.Add(it.Titulo ?? string.Empty);
                lvi.SubItems.Add(it.Local ?? string.Empty);
                lvi.SubItems.Add(it.DataHora.ToString("dd/MM/yyyy HH:mm"));
                lvi.SubItems.Add(it.Prioridade ?? string.Empty);
                lvi.Tag = it;
                listView1.Items.Add(lvi);
            }
            listView1.EndUpdate();

            AjustarColunasListView();
        }

        private void AjustarColunasListView()
        {
            if (listView1.Columns.Count < 5) return;

            const int minTitulo = 120;
            int fixas = codigo.Width + local.Width + dataHora.Width + prioridade.Width;

            bool temScroll = listView1.Items.Count > 0 &&
                listView1.GetItemRect(0).Height * listView1.Items.Count > listView1.ClientSize.Height;

            int scroll = temScroll ? SystemInformation.VerticalScrollBarWidth : 0;
            int livre = listView1.ClientSize.Width - fixas - scroll - 4;

            titulo.Width = Math.Max(minTitulo, livre);
        }

        private void FillInputFields(Evento item)
        {
            textBox1.Text = item.Codigo.ToString();
            textBox2.Text = item.Titulo ?? string.Empty;
            textBox3.Text = item.Local ?? string.Empty;
            dateTimePicker1.Value = item.DataHora;
            textBox4.Text = item.Prioridade ?? string.Empty;
        }

        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            dateTimePicker1.Value = DateTime.Now;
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
