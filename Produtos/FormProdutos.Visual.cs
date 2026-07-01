using System.Drawing;
using System.Windows.Forms;

namespace SistemaIntegrado.Produtos
{
    partial class FormProdutos
    {
        private void ConfigureVisualStyles()
        {
            label1.Text = "Código";

            var rowHeightList = new ImageList
            {
                ImageSize = new Size(1, 36)
            };
            listView1.SmallImageList = rowHeightList;

            SetupCrudButton(button1, "Inserir",    Color.FromArgb(39, 119, 56));
            SetupCrudButton(button2, "Consultar",  Color.FromArgb(25, 100, 185));
            SetupCrudButton(button3, "Alterar",    Color.FromArgb(215, 78, 10));
            SetupCrudButton(button4, "Excluir",    Color.FromArgb(185, 30, 30));

            SetupFilterButton(button5,  "Listar Todos",    Color.FromArgb(80, 105, 125));
            SetupFilterButton(button6,  "Estoque Baixo",   Color.FromArgb(210, 140, 0));
            SetupFilterButton(button7,  "Ativos",          Color.FromArgb(39, 119, 56));
            SetupFilterButton(button8,  "Inativos",        Color.FromArgb(150, 30, 30));
            SetupFilterButton(button9,  "Pesquisar",       Color.FromArgb(95, 50, 170));
            SetupFilterButton(button10, "Ordenar A-Z",     Color.FromArgb(55, 80, 100));
        }

        private static void SetupCrudButton(Button button, string text, Color backColor)
        {
            button.Text = text;
            button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.15f);
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.UseVisualStyleBackColor = false;
        }

        private static void SetupFilterButton(Button button, string text, Color backColor)
        {
            button.Text = text;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.15f);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }
    }
}
