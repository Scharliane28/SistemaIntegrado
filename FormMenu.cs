using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaIntegrado.Produtos;
using SistemaIntegrado.Eventos;
using SistemaIntegrado.Chamados;

namespace SistemaIntegrado
{
    /// <summary>
    /// Menu principal do sistema integrado: abre cada atividade em uma janela própria.
    ///   Atividade 1 -> Controle de Estoque (Produtos)
    ///   Atividade 2 -> Gestão de Eventos
    ///   Atividade 3 -> Chamados de Suporte (Helpdesk)
    /// </summary>
    public class FormMenu : Form
    {
        public FormMenu()
        {
            Text = "Sistema Integrado - Atividades 1, 2 e 3";
            ClientSize = new Size(560, 480);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var panelHeader = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.FromArgb(22, 50, 85) };
            var labelTitulo = new Label
            {
                Text = "  SISTEMA INTEGRADO",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 55,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var labelSubtitulo = new Label
            {
                Text = "  Atividades 1, 2 e 3 - Engenharia Reversa de Banco de Dados",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(190, 205, 225),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelHeader.Controls.Add(labelSubtitulo);
            panelHeader.Controls.Add(labelTitulo);

            var btnProdutos = CriarBotaoMenu("1. Controle de Estoque (Produtos)", Color.FromArgb(39, 119, 56), 130);
            var btnEventos = CriarBotaoMenu("2. Gestão de Eventos", Color.FromArgb(25, 100, 185), 220);
            var btnChamados = CriarBotaoMenu("3. Chamados de Suporte (Helpdesk)", Color.FromArgb(215, 78, 10), 310);
            var btnSair = CriarBotaoMenu("Sair", Color.FromArgb(120, 120, 120), 410);

            btnProdutos.Click += (s, e) => AbrirForm(new FormProdutos());
            btnEventos.Click += (s, e) => AbrirForm(new FormEventos());
            btnChamados.Click += (s, e) => AbrirForm(new FormChamados());
            btnSair.Click += (s, e) => Close();

            Controls.Add(btnSair);
            Controls.Add(btnChamados);
            Controls.Add(btnEventos);
            Controls.Add(btnProdutos);
            Controls.Add(panelHeader);
        }

        private Button CriarBotaoMenu(string texto, Color cor, int top)
        {
            var btn = new Button
            {
                Text = texto,
                Location = new Point(40, top),
                Size = new Size(480, 65),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = cor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(cor, 0.15f);
            return btn;
        }

        private void AbrirForm(Form form)
        {
            try
            {
                Hide();
                form.ShowDialog();
            }
            finally
            {
                Show();
            }
        }
    }
}
