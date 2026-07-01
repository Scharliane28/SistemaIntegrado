namespace SistemaIntegrado.Eventos
{
    partial class FormEventos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            labelTitulo = new Label();
            groupBoxDados = new GroupBox();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label5 = new Label();
            textBox4 = new TextBox();
            panelAcoes = new Panel();
            labelAcoes = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            panelFiltros = new Panel();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            labelPesquisa = new Label();
            textBox5 = new TextBox();
            button9 = new Button();
            button10 = new Button();
            listView1 = new ListView();
            codigo = new ColumnHeader();
            titulo = new ColumnHeader();
            local = new ColumnHeader();
            dataHora = new ColumnHeader();
            prioridade = new ColumnHeader();
            panelHeader.SuspendLayout();
            groupBoxDados.SuspendLayout();
            panelAcoes.SuspendLayout();
            panelFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(22, 50, 85);
            panelHeader.Controls.Add(labelTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(2);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(896, 39);
            panelHeader.TabIndex = 0;
            // 
            // labelTitulo
            // 
            labelTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Location = new Point(14, 0);
            labelTitulo.Margin = new Padding(2, 0, 2, 0);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(420, 39);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "  GESTÃO DE EVENTOS";
            labelTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBoxDados
            // 
            groupBoxDados.BackColor = Color.White;
            groupBoxDados.Controls.Add(label1);
            groupBoxDados.Controls.Add(textBox1);
            groupBoxDados.Controls.Add(label2);
            groupBoxDados.Controls.Add(textBox2);
            groupBoxDados.Controls.Add(label3);
            groupBoxDados.Controls.Add(textBox3);
            groupBoxDados.Controls.Add(label4);
            groupBoxDados.Controls.Add(dateTimePicker1);
            groupBoxDados.Controls.Add(label5);
            groupBoxDados.Controls.Add(textBox4);
            groupBoxDados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxDados.ForeColor = Color.FromArgb(22, 50, 85);
            groupBoxDados.Location = new Point(8, 45);
            groupBoxDados.Margin = new Padding(2);
            groupBoxDados.Name = "groupBoxDados";
            groupBoxDados.Padding = new Padding(2);
            groupBoxDados.Size = new Size(357, 159);
            groupBoxDados.TabIndex = 1;
            groupBoxDados.TabStop = false;
            groupBoxDados.Text = "Dados do Evento";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(55, 65, 80);
            label1.Location = new Point(10, 23);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(53, 19);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(235, 238, 245);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.FromArgb(80, 90, 110);
            textBox1.Location = new Point(94, 20);
            textBox1.Margin = new Padding(2);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(64, 27);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(55, 65, 80);
            label2.Location = new Point(10, 47);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(43, 19);
            label2.TabIndex = 2;
            label2.Text = "Título";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Location = new Point(94, 44);
            textBox2.Margin = new Padding(2);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(249, 27);
            textBox2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(55, 65, 80);
            label3.Location = new Point(10, 74);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(40, 19);
            label3.TabIndex = 4;
            label3.Text = "Local";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Location = new Point(94, 71);
            textBox3.Margin = new Padding(2);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(249, 27);
            textBox3.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(55, 65, 80);
            label4.Location = new Point(10, 101);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(81, 19);
            label4.TabIndex = 6;
            label4.Text = "Data / Hora";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 10.5F);
            dateTimePicker1.Location = new Point(94, 98);
            dateTimePicker1.Margin = new Padding(2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(155, 26);
            dateTimePicker1.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(55, 65, 80);
            label5.Location = new Point(10, 130);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(71, 19);
            label5.TabIndex = 8;
            label5.Text = "Prioridade";
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Font = new Font("Segoe UI", 11F);
            textBox4.Location = new Point(94, 127);
            textBox4.Margin = new Padding(2);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(155, 27);
            textBox4.TabIndex = 9;
            // 
            // panelAcoes
            // 
            panelAcoes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelAcoes.BackColor = Color.FromArgb(240, 244, 248);
            panelAcoes.Controls.Add(labelAcoes);
            panelAcoes.Controls.Add(button1);
            panelAcoes.Controls.Add(button2);
            panelAcoes.Controls.Add(button3);
            panelAcoes.Controls.Add(button4);
            panelAcoes.Location = new Point(374, 45);
            panelAcoes.Margin = new Padding(2);
            panelAcoes.Name = "panelAcoes";
            panelAcoes.Size = new Size(513, 159);
            panelAcoes.TabIndex = 2;
            // 
            // labelAcoes
            // 
            labelAcoes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            labelAcoes.ForeColor = Color.FromArgb(22, 50, 85);
            labelAcoes.Location = new Point(0, 5);
            labelAcoes.Margin = new Padding(2, 0, 2, 0);
            labelAcoes.Name = "labelAcoes";
            labelAcoes.Size = new Size(518, 13);
            labelAcoes.TabIndex = 0;
            labelAcoes.Text = "  Ações";
            labelAcoes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            button1.Location = new Point(14, 57);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(112, 35);
            button1.TabIndex = 1;
            button1.Text = "Inserir";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(136, 57);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(112, 35);
            button2.TabIndex = 2;
            button2.Text = "Consultar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(259, 57);
            button3.Margin = new Padding(2);
            button3.Name = "button3";
            button3.Size = new Size(112, 35);
            button3.TabIndex = 3;
            button3.Text = "Alterar";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(382, 57);
            button4.Margin = new Padding(2);
            button4.Name = "button4";
            button4.Size = new Size(112, 35);
            button4.TabIndex = 4;
            button4.Text = "Excluir";
            button4.UseVisualStyleBackColor = true;
            // 
            // panelFiltros
            // 
            panelFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFiltros.BackColor = Color.FromArgb(227, 235, 247);
            panelFiltros.Controls.Add(button5);
            panelFiltros.Controls.Add(button6);
            panelFiltros.Controls.Add(button7);
            panelFiltros.Controls.Add(button8);
            panelFiltros.Controls.Add(labelPesquisa);
            panelFiltros.Controls.Add(textBox5);
            panelFiltros.Controls.Add(button9);
            panelFiltros.Controls.Add(button10);
            panelFiltros.Location = new Point(8, 210);
            panelFiltros.Margin = new Padding(2);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(879, 33);
            panelFiltros.TabIndex = 3;
            // 
            // button5
            // 
            button5.Location = new Point(6, 6);
            button5.Margin = new Padding(2);
            button5.Name = "button5";
            button5.Size = new Size(97, 20);
            button5.TabIndex = 0;
            button5.Text = "Listar Todos";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(108, 6);
            button6.Margin = new Padding(2);
            button6.Name = "button6";
            button6.Size = new Size(97, 20);
            button6.TabIndex = 1;
            button6.Text = "Eventos de Hoje";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(210, 6);
            button7.Margin = new Padding(2);
            button7.Name = "button7";
            button7.Size = new Size(97, 20);
            button7.TabIndex = 2;
            button7.Text = "Próximos";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(312, 6);
            button8.Margin = new Padding(2);
            button8.Name = "button8";
            button8.Size = new Size(106, 20);
            button8.TabIndex = 3;
            button8.Text = "Alta Prioridade";
            button8.UseVisualStyleBackColor = true;
            // 
            // labelPesquisa
            // 
            labelPesquisa.AutoSize = true;
            labelPesquisa.Font = new Font("Segoe UI", 9F);
            labelPesquisa.ForeColor = Color.FromArgb(55, 65, 80);
            labelPesquisa.Location = new Point(429, 10);
            labelPesquisa.Margin = new Padding(2, 0, 2, 0);
            labelPesquisa.Name = "labelPesquisa";
            labelPesquisa.Size = new Size(45, 15);
            labelPesquisa.TabIndex = 4;
            labelPesquisa.Text = "Buscar:";
            // 
            // textBox5
            // 
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Font = new Font("Segoe UI", 10F);
            textBox5.Location = new Point(480, 8);
            textBox5.Margin = new Padding(2);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(147, 25);
            textBox5.TabIndex = 5;
            // 
            // button9
            // 
            button9.Location = new Point(634, 6);
            button9.Margin = new Padding(2);
            button9.Name = "button9";
            button9.Size = new Size(97, 20);
            button9.TabIndex = 6;
            button9.Text = "Pesquisar";
            button9.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            button10.Location = new Point(736, 6);
            button10.Margin = new Padding(2);
            button10.Name = "button10";
            button10.Size = new Size(108, 20);
            button10.TabIndex = 7;
            button10.Text = "Ordenar por Data";
            button10.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            listView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listView1.BackColor = Color.White;
            listView1.BorderStyle = BorderStyle.None;
            listView1.Columns.AddRange(new ColumnHeader[] { codigo, titulo, local, dataHora, prioridade });
            listView1.Font = new Font("Segoe UI", 10F);
            listView1.FullRowSelect = true;
            listView1.Location = new Point(8, 249);
            listView1.Margin = new Padding(2);
            listView1.Name = "listView1";
            listView1.OwnerDraw = true;
            listView1.Size = new Size(879, 267);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // codigo
            // 
            codigo.Text = "Código";
            codigo.Width = 85;
            // 
            // titulo
            // 
            titulo.Text = "Título";
            titulo.Width = 330;
            // 
            // local
            // 
            local.Text = "Local";
            local.Width = 200;
            // 
            // dataHora
            // 
            dataHora.Text = "Data / Hora";
            dataHora.Width = 170;
            // 
            // prioridade
            // 
            prioridade.Text = "Prioridade";
            prioridade.Width = 145;
            // 
            // FormEventos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(896, 525);
            Controls.Add(listView1);
            Controls.Add(panelFiltros);
            Controls.Add(panelAcoes);
            Controls.Add(groupBoxDados);
            Controls.Add(panelHeader);
            Margin = new Padding(2);
            Name = "FormEventos";
            Text = "Gestão de Eventos";
            panelHeader.ResumeLayout(false);
            groupBoxDados.ResumeLayout(false);
            groupBoxDados.PerformLayout();
            panelAcoes.ResumeLayout(false);
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitulo;
        private GroupBox groupBoxDados;
        private Panel panelAcoes;
        private Label labelAcoes;
        private Panel panelFiltros;
        private Label labelPesquisa;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private TextBox textBox5;
        private ListView listView1;
        private ColumnHeader codigo;
        private ColumnHeader titulo;
        private ColumnHeader local;
        private ColumnHeader dataHora;
        private ColumnHeader prioridade;
    }
}
