namespace SistemaIntegrado.Produtos
{
    partial class FormProdutos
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
            textBox4 = new TextBox();
            label6 = new Label();
            textBox6 = new TextBox();
            label5 = new Label();
            checkBox1 = new CheckBox();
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
            nome = new ColumnHeader();
            categoria = new ColumnHeader();
            preco = new ColumnHeader();
            quantidade = new ColumnHeader();
            status = new ColumnHeader();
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
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1280, 65);
            panelHeader.TabIndex = 0;
            // 
            // labelTitulo
            // 
            labelTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Location = new Point(20, 0);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(600, 65);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "  CONTROLE DE ESTOQUE";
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
            groupBoxDados.Controls.Add(textBox4);
            groupBoxDados.Controls.Add(label6);
            groupBoxDados.Controls.Add(textBox6);
            groupBoxDados.Controls.Add(label5);
            groupBoxDados.Controls.Add(checkBox1);
            groupBoxDados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxDados.ForeColor = Color.FromArgb(22, 50, 85);
            groupBoxDados.Location = new Point(12, 75);
            groupBoxDados.Name = "groupBoxDados";
            groupBoxDados.Size = new Size(510, 265);
            groupBoxDados.TabIndex = 1;
            groupBoxDados.TabStop = false;
            groupBoxDados.Text = "Dados do Produto";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(55, 65, 80);
            label1.Location = new Point(15, 30);
            label1.Name = "label1";
            label1.Size = new Size(77, 28);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(235, 238, 245);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.FromArgb(80, 90, 110);
            textBox1.Location = new Point(135, 27);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(90, 32);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(55, 65, 80);
            label2.Location = new Point(15, 68);
            label2.Name = "label2";
            label2.Size = new Size(96, 28);
            label2.TabIndex = 2;
            label2.Text = "Nome";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Location = new Point(135, 65);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(355, 32);
            textBox2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(55, 65, 80);
            label3.Location = new Point(15, 106);
            label3.Name = "label3";
            label3.Size = new Size(97, 28);
            label3.TabIndex = 4;
            label3.Text = "Categoria";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Location = new Point(135, 103);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(355, 32);
            textBox3.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(55, 65, 80);
            label4.Location = new Point(15, 144);
            label4.Name = "label4";
            label4.Size = new Size(103, 28);
            label4.TabIndex = 6;
            label4.Text = "Preço (R$)";
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Font = new Font("Segoe UI", 11F);
            textBox4.Location = new Point(135, 141);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(150, 32);
            textBox4.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.FromArgb(55, 65, 80);
            label6.Location = new Point(15, 182);
            label6.Name = "label6";
            label6.Size = new Size(110, 28);
            label6.TabIndex = 8;
            label6.Text = "Quantidade";
            // 
            // textBox6
            // 
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Font = new Font("Segoe UI", 11F);
            textBox6.Location = new Point(135, 179);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(150, 32);
            textBox6.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(55, 65, 80);
            label5.Location = new Point(15, 220);
            label5.Name = "label5";
            label5.Size = new Size(99, 28);
            label5.TabIndex = 10;
            label5.Text = "Ativo";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 11F);
            checkBox1.Location = new Point(135, 220);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(22, 21);
            checkBox1.TabIndex = 11;
            checkBox1.UseVisualStyleBackColor = true;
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
            panelAcoes.Location = new Point(535, 75);
            panelAcoes.Name = "panelAcoes";
            panelAcoes.Size = new Size(733, 265);
            panelAcoes.TabIndex = 2;
            // 
            // labelAcoes
            // 
            labelAcoes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            labelAcoes.ForeColor = Color.FromArgb(22, 50, 85);
            labelAcoes.Location = new Point(0, 8);
            labelAcoes.Name = "labelAcoes";
            labelAcoes.Size = new Size(740, 22);
            labelAcoes.TabIndex = 0;
            labelAcoes.Text = "  Ações";
            labelAcoes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            button1.Location = new Point(20, 95);
            button1.Name = "button1";
            button1.Size = new Size(160, 58);
            button1.TabIndex = 1;
            button1.Text = "Inserir";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(195, 95);
            button2.Name = "button2";
            button2.Size = new Size(160, 58);
            button2.TabIndex = 2;
            button2.Text = "Consultar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(370, 95);
            button3.Name = "button3";
            button3.Size = new Size(160, 58);
            button3.TabIndex = 3;
            button3.Text = "Alterar";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(545, 95);
            button4.Name = "button4";
            button4.Size = new Size(160, 58);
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
            panelFiltros.Location = new Point(12, 350);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(1256, 55);
            panelFiltros.TabIndex = 3;
            // 
            // button5
            // 
            button5.Location = new Point(8, 10);
            button5.Name = "button5";
            button5.Size = new Size(138, 34);
            button5.TabIndex = 0;
            button5.Text = "Listar Todos";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(154, 10);
            button6.Name = "button6";
            button6.Size = new Size(138, 34);
            button6.TabIndex = 1;
            button6.Text = "Estoque Baixo";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(300, 10);
            button7.Name = "button7";
            button7.Size = new Size(138, 34);
            button7.TabIndex = 2;
            button7.Text = "Ativos";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(446, 10);
            button8.Name = "button8";
            button8.Size = new Size(152, 34);
            button8.TabIndex = 3;
            button8.Text = "Inativos";
            button8.UseVisualStyleBackColor = true;
            // 
            // labelPesquisa
            // 
            labelPesquisa.AutoSize = true;
            labelPesquisa.Font = new Font("Segoe UI", 9F);
            labelPesquisa.ForeColor = Color.FromArgb(55, 65, 80);
            labelPesquisa.Location = new Point(613, 17);
            labelPesquisa.Name = "labelPesquisa";
            labelPesquisa.Size = new Size(67, 25);
            labelPesquisa.TabIndex = 4;
            labelPesquisa.Text = "Buscar:";
            // 
            // textBox5
            // 
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Font = new Font("Segoe UI", 10F);
            textBox5.Location = new Point(686, 13);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(209, 34);
            textBox5.TabIndex = 5;
            // 
            // button9
            // 
            button9.Location = new Point(905, 10);
            button9.Name = "button9";
            button9.Size = new Size(138, 34);
            button9.TabIndex = 6;
            button9.Text = "Pesquisar";
            button9.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            button10.Location = new Point(1052, 10);
            button10.Name = "button10";
            button10.Size = new Size(155, 34);
            button10.TabIndex = 7;
            button10.Text = "Ordenar A-Z";
            button10.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            listView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listView1.BackColor = Color.White;
            listView1.BorderStyle = BorderStyle.None;
            listView1.CheckBoxes = true;
            listView1.Columns.AddRange(new ColumnHeader[] { codigo, nome, categoria, preco, quantidade, status });
            listView1.Font = new Font("Segoe UI", 10F);
            listView1.FullRowSelect = true;
            listView1.Location = new Point(12, 415);
            listView1.Name = "listView1";
            listView1.OwnerDraw = true;
            listView1.Size = new Size(1256, 445);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // codigo
            // 
            codigo.Text = "Código";
            codigo.Width = 85;
            // 
            // nome
            // 
            nome.Text = "Nome";
            nome.Width = 320;
            // 
            // categoria
            // 
            categoria.Text = "Categoria";
            categoria.Width = 170;
            // 
            // preco
            // 
            preco.Text = "Preço";
            preco.Width = 130;
            // 
            // quantidade
            // 
            quantidade.Text = "Quantidade";
            quantidade.Width = 130;
            // 
            // status
            // 
            status.Text = "Status";
            status.Width = 130;
            // 
            // FormProdutos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(1280, 875);
            Controls.Add(listView1);
            Controls.Add(panelFiltros);
            Controls.Add(panelAcoes);
            Controls.Add(groupBoxDados);
            Controls.Add(panelHeader);
            Name = "FormProdutos";
            Text = "Controle de Estoque";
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
        private Label label6;
        private Label label5;
        private CheckBox checkBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox6;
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
        private ColumnHeader nome;
        private ColumnHeader categoria;
        private ColumnHeader preco;
        private ColumnHeader quantidade;
        private ColumnHeader status;
    }
}
