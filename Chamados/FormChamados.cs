using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SistemaIntegrado.Chamados
{
    /// <summary>
    /// FASE 3 - Construção da UI (Atividade 3)
    /// ListView em modo OwnerDraw, pintando cada linha conforme o status:
    ///   Aberto          -> vermelho (urgente)
    ///   Em Atendimento  -> laranja
    ///   Resolvido       -> verde plano com texto cinza discreto
    /// </summary>
    public partial class FormChamados : Form
    {
        private readonly ChamadoDAO _dao;
        private int? _idSelecionado;

        // ---- controles ----
        private Panel panelHeader = null!;
        private Label labelTitulo = null!;
        private GroupBox groupBoxDados = null!;
        private TextBox txtId = null!, txtCliente = null!, txtEquipamento = null!, txtDefeito = null!;
        private DateTimePicker dtpAbertura = null!;
        private ComboBox cmbStatus = null!;
        private Panel panelAcoes = null!;
        private Button btnNovo = null!, btnSalvar = null!, btnExcluir = null!;
        private Panel panelFiltros = null!;
        private Button btnTodos = null!, btnAbertos = null!, btnAtendimento = null!, btnResolvidos = null!, btnPesquisar = null!;
        private TextBox txtBusca = null!;
        private ListView listView1 = null!;
        private ColumnHeader colId = null!, colCliente = null!, colEquip = null!, colDefeito = null!, colData = null!, colStatus = null!;

        public FormChamados()
        {
            InitializeComponent();

            try
            {
                _dao = new ChamadoDAO();
                RefreshListView(_dao.ListarTodos());
            }
            catch (Exception ex)
            {
                _dao = null!;
                MostrarErroDb(ex, "conectar ao banco de dados");
            }
        }

        // ══════════════════════════ Montagem da UI ══════════════════════════

        private void InitializeComponent()
        {
            Text = "Gestão de Chamados de Suporte";
            ClientSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 244, 248);

            // ---- Header ----
            panelHeader = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(22, 50, 85) };
            labelTitulo = new Label
            {
                Text = "  CHAMADOS DE SUPORTE TÉCNICO",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelHeader.Controls.Add(labelTitulo);

            // ---- Dados ----
            groupBoxDados = new GroupBox
            {
                Text = "Dados do Chamado",
                Location = new Point(12, 77),
                Size = new Size(1060, 150),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 50, 85)
            };

            var lblId = new Label { Text = "ID", Location = new Point(15, 30), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtId = new TextBox { Location = new Point(60, 27), Width = 60, ReadOnly = true, BackColor = Color.FromArgb(235, 238, 245), BorderStyle = BorderStyle.FixedSingle };

            var lblCliente = new Label { Text = "Cliente", Location = new Point(140, 30), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtCliente = new TextBox { Location = new Point(210, 27), Width = 260, BorderStyle = BorderStyle.FixedSingle };

            var lblEquip = new Label { Text = "Equipamento", Location = new Point(490, 30), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtEquipamento = new TextBox { Location = new Point(605, 27), Width = 230, BorderStyle = BorderStyle.FixedSingle };

            var lblData = new Label { Text = "Abertura", Location = new Point(860, 30), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            dtpAbertura = new DateTimePicker { Location = new Point(940, 27), Width = 105, Format = DateTimePickerFormat.Short };

            var lblDefeito = new Label { Text = "Defeito", Location = new Point(15, 75), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtDefeito = new TextBox { Location = new Point(90, 72), Width = 780, Height = 55, Multiline = true, BorderStyle = BorderStyle.FixedSingle };

            var lblStatus = new Label { Text = "Status", Location = new Point(890, 75), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cmbStatus = new ComboBox { Location = new Point(940, 72), Width = 105, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Aberto", "Em Atendimento", "Resolvido" });
            cmbStatus.SelectedIndex = 0;

            groupBoxDados.Controls.AddRange(new Control[]
            {
                lblId, txtId, lblCliente, txtCliente, lblEquip, txtEquipamento, lblData, dtpAbertura,
                lblDefeito, txtDefeito, lblStatus, cmbStatus
            });

            // ---- Ações ----
            panelAcoes = new Panel { Location = new Point(12, 235), Size = new Size(1060, 55), BackColor = Color.FromArgb(240, 244, 248) };
            btnNovo = new Button { Text = "Novo", Location = new Point(0, 0), Size = new Size(150, 45) };
            btnSalvar = new Button { Text = "Salvar", Location = new Point(160, 0), Size = new Size(150, 45) };
            btnExcluir = new Button { Text = "Excluir", Location = new Point(320, 0), Size = new Size(150, 45) };
            SetupCrudButton(btnNovo, Color.FromArgb(80, 105, 125));
            SetupCrudButton(btnSalvar, Color.FromArgb(39, 119, 56));
            SetupCrudButton(btnExcluir, Color.FromArgb(185, 30, 30));

            btnNovo.Click += BtnNovo_Click;
            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            panelAcoes.Controls.AddRange(new Control[] { btnNovo, btnSalvar, btnExcluir });

            // ---- Filtros ----
            panelFiltros = new Panel { Location = new Point(12, 300), Size = new Size(1060, 40), BackColor = Color.FromArgb(227, 235, 247) };
            btnTodos = new Button { Text = "Todos", Location = new Point(6, 4), Size = new Size(110, 32) };
            btnAbertos = new Button { Text = "Abertos", Location = new Point(122, 4), Size = new Size(110, 32) };
            btnAtendimento = new Button { Text = "Em Atendimento", Location = new Point(238, 4), Size = new Size(140, 32) };
            btnResolvidos = new Button { Text = "Resolvidos", Location = new Point(384, 4), Size = new Size(120, 32) };
            var lblBusca = new Label { Text = "Buscar:", Location = new Point(560, 10), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtBusca = new TextBox { Location = new Point(625, 6), Width = 220, BorderStyle = BorderStyle.FixedSingle };
            btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(855, 4), Size = new Size(120, 32) };

            SetupFilterButton(btnTodos, Color.FromArgb(80, 105, 125));
            SetupFilterButton(btnAbertos, Color.FromArgb(185, 30, 30));
            SetupFilterButton(btnAtendimento, Color.FromArgb(215, 130, 0));
            SetupFilterButton(btnResolvidos, Color.FromArgb(39, 119, 56));
            SetupFilterButton(btnPesquisar, Color.FromArgb(95, 50, 170));

            btnTodos.Click += (s, e) => TryDb(() => RefreshListView(_dao.ListarTodos()));
            btnAbertos.Click += (s, e) => TryDb(() => RefreshListView(_dao.ListarAbertos()));
            btnAtendimento.Click += (s, e) => TryDb(() => RefreshListView(_dao.ListarEmAtendimento()));
            btnResolvidos.Click += (s, e) => TryDb(() => RefreshListView(_dao.ListarResolvidos()));
            btnPesquisar.Click += BtnPesquisar_Click;

            panelFiltros.Controls.AddRange(new Control[]
            {
                btnTodos, btnAbertos, btnAtendimento, btnResolvidos, lblBusca, txtBusca, btnPesquisar
            });

            // ---- ListView ----
            colId = new ColumnHeader { Text = "ID", Width = 60 };
            colCliente = new ColumnHeader { Text = "Cliente", Width = 200 };
            colEquip = new ColumnHeader { Text = "Equipamento", Width = 170 };
            colDefeito = new ColumnHeader { Text = "Defeito", Width = 330 };
            colData = new ColumnHeader { Text = "Abertura", Width = 100 };
            colStatus = new ColumnHeader { Text = "Status", Width = 150 };

            listView1 = new ListView
            {
                Location = new Point(12, 350),
                Size = new Size(1060, 330),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                OwnerDraw = true,
                BorderStyle = BorderStyle.None,
                HideSelection = false,
                Font = new Font("Segoe UI", 10F)
            };
            listView1.Columns.AddRange(new[] { colId, colCliente, colEquip, colDefeito, colData, colStatus });
            listView1.DrawColumnHeader += ListView1_DrawColumnHeader;
            listView1.DrawItem += (s, e) => { };
            listView1.DrawSubItem += ListView1_DrawSubItem;
            listView1.SelectedIndexChanged += ListView1_SelectedIndexChanged;

            Controls.Add(listView1);
            Controls.Add(panelFiltros);
            Controls.Add(panelAcoes);
            Controls.Add(groupBoxDados);
            Controls.Add(panelHeader);
        }

        private static void SetupCrudButton(Button button, Color backColor)
        {
            button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private static void SetupFilterButton(Button button, Color backColor)
        {
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        // ══════════════════════════ OwnerDraw ══════════════════════════

        private void ListView1_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
        {
            using var bg = new SolidBrush(Color.FromArgb(22, 50, 85));
            e.Graphics.FillRectangle(bg, e.Bounds);
            var textRect = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header?.Text ?? string.Empty,
                new Font("Segoe UI", 9.5F, FontStyle.Bold), textRect, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void ListView1_DrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
        {
            if (e.Item == null || e.SubItem == null) return;

            string status = e.Item.SubItems[5].Text;

            Color corFundo;
            Color corTexto;
            FontStyle estilo = FontStyle.Regular;

            switch (status)
            {
                case "Aberto":
                    corFundo = Color.FromArgb(220, 53, 69);   // vermelho - urgente
                    corTexto = Color.White;
                    estilo = FontStyle.Bold;
                    break;
                case "Em Atendimento":
                    corFundo = Color.FromArgb(255, 165, 0);   // laranja
                    corTexto = Color.Black;
                    break;
                case "Resolvido":
                    corFundo = Color.FromArgb(198, 239, 206); // verde plano
                    corTexto = Color.Gray;                    // texto discreto
                    break;
                default:
                    corFundo = e.Item.Selected ? Color.FromArgb(210, 228, 255) : Color.White;
                    corTexto = Color.FromArgb(40, 50, 65);
                    break;
            }

            if (e.Item.Selected)
                corFundo = ControlPaint.Dark(corFundo, 0.1f);

            using (var bgBrush = new SolidBrush(corFundo))
                e.Graphics.FillRectangle(bgBrush, e.Bounds);

            using var font = new Font("Segoe UI", 10F, estilo);
            var rect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, font, rect, corTexto,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        // ══════════════════════════ Carregamento ══════════════════════════

        private void RefreshListView(IEnumerable<Chamado> fonte)
        {
            var lista = fonte.ToList();
            listView1.BeginUpdate();
            listView1.Items.Clear();
            foreach (var c in lista)
            {
                var lvi = new ListViewItem(c.IdChamado.ToString());
                lvi.SubItems.Add(c.Cliente ?? string.Empty);
                lvi.SubItems.Add(c.Equipamento ?? string.Empty);
                lvi.SubItems.Add(c.Defeito ?? string.Empty);
                lvi.SubItems.Add(c.DataAbertura.ToString("dd/MM/yyyy"));
                lvi.SubItems.Add(c.Status);
                lvi.Tag = c;
                listView1.Items.Add(lvi);
            }
            listView1.EndUpdate();
        }

        // ══════════════════════════ Eventos ══════════════════════════

        private void ListView1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            if (listView1.SelectedItems[0].Tag is Chamado c)
                FillInputFields(c);
        }

        private void BtnNovo_Click(object? sender, EventArgs e)
        {
            _idSelecionado = null;
            txtId.Clear();
            txtCliente.Clear();
            txtEquipamento.Clear();
            txtDefeito.Clear();
            dtpAbertura.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;
            listView1.SelectedItems.Clear();
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text) ||
                string.IsNullOrWhiteSpace(txtEquipamento.Text) ||
                string.IsNullOrWhiteSpace(txtDefeito.Text))
            {
                MessageBox.Show("Preencha cliente, equipamento e defeito.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var chamado = new Chamado
            {
                IdChamado = _idSelecionado ?? 0,
                Cliente = txtCliente.Text.Trim(),
                Equipamento = txtEquipamento.Text.Trim(),
                Defeito = txtDefeito.Text.Trim(),
                DataAbertura = dtpAbertura.Value.Date,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Aberto"
            };

            TryDb(() =>
            {
                if (_idSelecionado.HasValue)
                {
                    _dao.Alterar(chamado);
                }
                else
                {
                    int novoId = _dao.Inserir(chamado);
                    txtId.Text = novoId.ToString();
                }

                RefreshListView(_dao.ListarTodos());
            });
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            int? idAlvo = _idSelecionado;
            if (idAlvo == null && listView1.SelectedItems.Count > 0 &&
                listView1.SelectedItems[0].Tag is Chamado sel)
                idAlvo = sel.IdChamado;

            if (idAlvo == null)
            {
                MessageBox.Show("Selecione um chamado na lista para excluir.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Excluir este chamado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            TryDb(() =>
            {
                _dao.Excluir(idAlvo.Value);
                RefreshListView(_dao.ListarTodos());
                BtnNovo_Click(sender, e);
            });
        }

        private void BtnPesquisar_Click(object? sender, EventArgs e)
        {
            var termo = txtBusca.Text.Trim();
            if (string.IsNullOrEmpty(termo))
            {
                MessageBox.Show("Informe um termo para pesquisar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TryDb(() => RefreshListView(_dao.Pesquisar(termo)));
        }

        // ══════════════════════════ Helpers ══════════════════════════

        private void FillInputFields(Chamado c)
        {
            _idSelecionado = c.IdChamado;
            txtId.Text = c.IdChamado.ToString();
            txtCliente.Text = c.Cliente ?? string.Empty;
            txtEquipamento.Text = c.Equipamento ?? string.Empty;
            txtDefeito.Text = c.Defeito ?? string.Empty;
            dtpAbertura.Value = c.DataAbertura;
            cmbStatus.SelectedItem = c.Status;
        }

        private void TryDb(Action acao)
        {
            try { acao(); }
            catch (Exception ex) { MostrarErroDb(ex, "executar a operação"); }
        }

        private static void MostrarErroDb(Exception ex, string contexto)
        {
            MessageBox.Show(
                $"Erro ao {contexto}:\n\n{ex.Message}\n\n" +
                "Verifique as configurações em Infra\\DatabaseConfig.cs",
                "Erro de Banco de Dados",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
