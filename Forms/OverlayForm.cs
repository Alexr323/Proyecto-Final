using Babelz.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Babelz.Forms
{
    public partial class OverlayForm : Form
    {
        private TranslationService translationService =
            new TranslationService();

        private Label processingLabel;

        public OverlayForm()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += OverlayForm_KeyDown;

            this.BackColor = Color.FromArgb(0, 41, 85);

            // TAMAÑO COMPACTO PERO CÓMODO PARA LEER
            this.Size = new Size(900, 260);

            // LOGO
            PictureBox logo = new PictureBox();

            logo.Image = Properties.Resources.Logo;
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.BackColor = Color.Transparent;
            logo.Size = new Size(65, 65);
            logo.Location = new Point(15, 10);

            this.Controls.Add(logo);
            logo.BringToFront();

            // CUADRO DE TEXTO
            richTextBox.Location = new Point(95, 15);

            richTextBox.Size = new Size(
                this.ClientSize.Width - 115,
                this.ClientSize.Height - 85);

            richTextBox.Font =
                new Font("Segoe UI", 16, FontStyle.Regular);

            richTextBox.ScrollBars =
                RichTextBoxScrollBars.Vertical;

            richTextBox.BringToFront();

            // SELECTOR DE IDIOMA
            comboBox.Location =
                new Point(15, this.ClientSize.Height - 55);

            comboBox.Size =
                new Size(250, 35);

            comboBox.Items.Clear();

            comboBox.Items.Add("Inglés");
            comboBox.Items.Add("Español");
            comboBox.Items.Add("Chino");
            comboBox.Items.Add("Hindi");
            comboBox.Items.Add("Francés");
            comboBox.Items.Add("Árabe");
            comboBox.Items.Add("Portugués");
            comboBox.Items.Add("Ruso");
            comboBox.Items.Add("Japonés");
            comboBox.Items.Add("Alemán");

            comboBox.SelectedIndex = 0;

            // BOTÓN
            Traslatebutton.Location =
                new Point(285, this.ClientSize.Height - 55);

            Traslatebutton.Size =
                new Size(150, 35);

            // PROCESANDO
            processingLabel = new Label();

            processingLabel.Text = "Procesando...";
            processingLabel.ForeColor = Color.White;
            processingLabel.BackColor =
                Color.FromArgb(0, 41, 85);

            processingLabel.Font =
                new Font("Segoe UI", 22, FontStyle.Bold);

            processingLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            processingLabel.Dock =
                DockStyle.Fill;

            processingLabel.Visible = false;

            this.Controls.Add(processingLabel);
            processingLabel.BringToFront();

            PositionOverlay();
        }

        public void ShowProcessing()
        {
            processingLabel.Text = "Procesando...";
            processingLabel.Visible = true;
            processingLabel.BringToFront();

            richTextBox.Visible = false;
            comboBox.Visible = false;
            Traslatebutton.Visible = false;

            Application.DoEvents();
        }

        public void SetText(string text)
        {
            processingLabel.Visible = false;

            richTextBox.Visible = true;
            comboBox.Visible = true;
            Traslatebutton.Visible = true;

            richTextBox.Text = text;
            richTextBox.BringToFront();
        }

        private void OverlayForm_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Hide();
                e.Handled = true;
            }
        }

        private void OverlayForm_Load(
            object sender,
            EventArgs e)
        {
            PositionOverlay();
        }

        private void PositionOverlay()
        {
            Rectangle area =
                Screen.PrimaryScreen.WorkingArea;

            int x =
                area.Left +
                (area.Width - this.Width) / 2;

            int y =
                area.Top +
                (area.Height - this.Height) / 2;

            this.Location =
                new Point(x, y);
        }

        private void richTextBox_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private async void Traslatebutton_Click(
            object sender,
            EventArgs e)
        {
            Traslatebutton.Enabled = false;

            try
            {
                string translated =
                    await translationService.TranslateText(
                        richTextBox.Text,
                        "en",
                        "es");

                richTextBox.Text = translated;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al traducir:\n\n" +
                    ex.Message,
                    "Babelz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Traslatebutton.Enabled = true;
            }
        }

        private void comboBox_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
        }
    }
}